using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Characters.Player;
using DG.Tweening;
using Scenes.InteractiveObject;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XInput;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace UI
{
    public class SignSpriteUI : MonoBehaviour
    {
        [Header("Visuals")] public GameObject BackgroundObject;
        public GameObject GlyphObject;
        private SpriteRenderer background_renderer_; // 对于手柄，这是主渲染器；对于键盘，这是背景
        private SpriteRenderer glyph_renderer_; // 仅用于键盘字符
        public Transform prompt_container_; // 整个提示UI的父级，用于做动画

        [Header("Animation")] public float press_duration_ = 0.15f;
        public float down_loading_duration_ = 0.4f;

        private PlayerInputHandler player_input_handler_;
        public Transform player_;
        [SerializeField]private bool is_active_;
        private bool is_keyboard_mode_;

        private IInteractable target_item_;

        private static readonly Dictionary<string, Sprite> sprite_cache_ = new();
        private readonly List<AsyncOperationHandle> load_handles_ = new();

        private Sprite normal_sprite_, down_sprite_, up_sprite_, down_loading_sprite_, glyph_sprite_;

        private Sequence press_animation_sequence_;
        private bool are_sprites_ready_;
        /// <summary>
        /// 上一次设备的关键UI，其会将键鼠视同为同一设备
        /// </summary>
        private Type last_used_device_type_;

        [SerializeField] private string DeriveUIPath = "Assets/ArtFiles/UI/";

        private CancellationTokenSource cancellation_token_source_;

        /// <summary>
        /// 进入图标交换流程标志位，当该标志位存在的时候不允许进行任何更新逻辑，直到图标更替完成
        /// </summary>
        private bool is_transitioning_ = false;

        private void Awake()
        {
            if (!player_) player_ = GameObject.FindGameObjectWithTag("Player").transform;
            player_input_handler_ = player_.GetComponent<PlayerInputHandler>();

            background_renderer_ = BackgroundObject.GetComponent<SpriteRenderer>();
            glyph_renderer_ = GlyphObject.GetComponent<SpriteRenderer>();
            background_renderer_.enabled = false;
            glyph_renderer_.enabled = false;
            is_active_ = false;
            are_sprites_ready_ = false;
            cancellation_token_source_ = new CancellationTokenSource();
        }

        private void OnEnable()
        {
            InputSystem.onActionChange += OnActionChange;
        }

        private void OnDisable()
        {
            InputSystem.onActionChange -= OnActionChange;
            cancellation_token_source_?.Cancel();
            cancellation_token_source_?.Dispose();
            cancellation_token_source_ = null;
            ReleaseHandles();
        }

        private void Update()
        {
            if (is_transitioning_)
            {
                return;
            }
            
            if (is_active_ && are_sprites_ready_)
                PlayPressAnimation();

            if (player_input_handler_.ConfirmInput && is_active_ && target_item_ != null)
            {
                target_item_.TriggerAction();
                player_input_handler_.UseConfirmInput();

                if (!target_item_.IsInteractive) HidePrompt();
            }
        }
        
        private void PlayPressAnimation()
        {
            if (press_animation_sequence_ != null && press_animation_sequence_.IsActive()) return;

            background_renderer_.sprite = normal_sprite_;
            if (glyph_sprite_ && glyph_renderer_.enabled) glyph_renderer_.sprite = glyph_sprite_;
            press_animation_sequence_ = DOTween.Sequence();
            press_animation_sequence_.AppendInterval(0.8f)
                .AppendCallback(() => background_renderer_.sprite = down_sprite_)
                .AppendInterval(press_duration_);

            if (down_loading_sprite_)
                press_animation_sequence_.AppendCallback(() => background_renderer_.sprite = down_loading_sprite_)
                    .AppendInterval(down_loading_duration_);

            if (up_sprite_)
                press_animation_sequence_.AppendCallback(() => background_renderer_.sprite = up_sprite_)
                    .AppendInterval(0.05f);

            press_animation_sequence_.AppendCallback(() => background_renderer_.sprite = normal_sprite_)
                .SetLoops(-1, LoopType.Restart);
        }


        private void LateUpdate()
        {
            // 保证子节点UI不会受到任何影响
            var ui_container = prompt_container_ ? prompt_container_ : transform;
            ui_container.rotation = Quaternion.identity;

            if (player_)
            {
                var parent_direction = Mathf.Sign(player_.lossyScale.x);
                ui_container.localScale = new Vector3(
                    Mathf.Abs(ui_container.localScale.x) * parent_direction,
                    ui_container.localScale.y,
                    ui_container.localScale.z
                );
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!other.CompareTag("Interactable")) return;
            var interactable = other.GetComponent<IInteractable>();
            if (interactable?.IsInteractive == false) return;

            if (!is_active_)
            {
                target_item_ = interactable;
                ShowPrompt();
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Interactable") && other.GetComponent<IInteractable>() == target_item_) HidePrompt();
        }

        private void ShowPrompt()
        {
            is_active_ = true;
            background_renderer_.enabled = true;
            glyph_renderer_.enabled = is_keyboard_mode_;
        }

        private void HidePrompt()
        {
            is_active_ = false;
            cancellation_token_source_?.Cancel();
            HideRender();
            target_item_ = null;
        }

        private void OnActionChange(object obj, InputActionChange action_change)
        {
            if (action_change != InputActionChange.ActionStarted) return;

            if (is_transitioning_)
            {
                return;
            }

            var current_device = ((InputAction)obj).activeControl.device;
            if (current_device == null) return;

            if (last_used_device_type_ == null)
            {
                last_used_device_type_ = current_device.GetType();
                press_animation_sequence_?.Kill();
                _ = UpdateVisuals(current_device);
                return;
            }

            if (last_used_device_type_ != null)
            {
                // 判断新旧设备是否属于同一个逻辑组
                var are_both_keyboard_mouse =
                    IsKeyboardOrMouse(last_used_device_type_) && IsKeyboardOrMouse(current_device);
                var are_same_device_type = last_used_device_type_ == current_device.GetType();

                // 如果它们同属键鼠组，或者它们的具体设备类型完全相同，则不更新
                if (are_both_keyboard_mouse || are_same_device_type) return;
            }

            last_used_device_type_ = current_device.GetType();
            press_animation_sequence_?.Kill();

            _ = is_active_ ? SwitchDeviceWithAnimation(current_device) : UpdateVisuals(current_device);
        }
        
        private async Task SwitchDeviceWithAnimation(InputDevice device)
        {
            // 1. 开始过度，设置标志位，终止旧动画
            is_transitioning_ = true;
            press_animation_sequence_?.Kill();

            // 2. 淡出旧的UI
            var fadeOutTime = 0.2f;
            background_renderer_.DOFade(0f, fadeOutTime);
            // 等待Glyph的淡出动画完成
            await glyph_renderer_.DOFade(0f, fadeOutTime).AsyncWaitForCompletion();

            // 隐藏Renderer，DOTween的Fade只改Alpha，最好配合禁用
            background_renderer_.enabled = false;
            glyph_renderer_.enabled = false;

            // 3. 异步加载新资源
            await UpdateVisuals(device);

            if (!is_active_)
            {
                is_transitioning_ = false;
                return;
            }

            // 4. 如果加载成功，则淡入新的UI
            if (are_sprites_ready_)
            {
                // 准备新的UI，先设置为透明
                background_renderer_.sprite = normal_sprite_;
                var bgColor = background_renderer_.color;
                background_renderer_.color = new Color(bgColor.r, bgColor.g, bgColor.b, 0f);
        
                if (is_keyboard_mode_ && glyph_sprite_)
                {
                    glyph_renderer_.sprite = glyph_sprite_;
                    var glyphColor = glyph_renderer_.color;
                    glyph_renderer_.color = new Color(glyphColor.r, glyphColor.g, glyphColor.b, 0f);
                }

                // 先启用，再开始动画
                background_renderer_.enabled = true;
                glyph_renderer_.enabled = is_keyboard_mode_;
        
                // 淡入动画
                var fadeInTime = 0.2f;
                background_renderer_.DOFade(1f, fadeInTime);
                await glyph_renderer_.DOFade(1f, fadeInTime).AsyncWaitForCompletion();
            }

            // 5. 过度结束，重置标志位
            is_transitioning_ = false;
        }

        private void HideRender()
        {
            if (background_renderer_) background_renderer_.enabled = false;
            if (glyph_renderer_) glyph_renderer_.enabled = false;
            press_animation_sequence_?.Kill();
        }

        private bool IsKeyboardOrMouse(Type deviceType)
        {
            return deviceType == typeof(Keyboard) || deviceType == typeof(Mouse);
        }

        private bool IsKeyboardOrMouse(InputDevice device)
        {
            return device is Keyboard or Mouse;
        }

        private async Task UpdateVisuals(InputDevice device)
        {
            cancellation_token_source_?.Cancel();
            cancellation_token_source_ = new CancellationTokenSource();

            var token = cancellation_token_source_.Token;

            are_sprites_ready_ = false;

            try
            {
                if (string.IsNullOrEmpty(DeriveUIPath)) return;

                var confirm_action = player_input_handler_.player_input.actions["Confirm"];
                var control = confirm_action.controls.FirstOrDefault(c => c.device == device) ??
                              confirm_action.controls[0];

                is_keyboard_mode_ = IsKeyboardOrMouse(device);

                var (normal, down, downLoading, up, glyph) =
                    await LoadAllSprites(device, control, is_keyboard_mode_, token);

                if (token.IsCancellationRequested) return;
                // 加载完成后，将数据赋给成员变量
                normal_sprite_ = normal;
                down_sprite_ = down;
                down_loading_sprite_ = downLoading;
                up_sprite_ = up;
                glyph_sprite_ = glyph;

                are_sprites_ready_ = true;
                press_animation_sequence_?.Kill();
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Sprite loading cancelled due to device switch.");
            }
            catch (Exception e)
            {
                are_sprites_ready_ = false;
                Debug.LogWarning(e);
            }
        }

        private (string atlas_name, string base_name) GetControllerSpriteInfo(InputDevice device, InputControl control)
        {
            var device_name = "";
            var device_source = "";
            var button_name = "";

            if (device is XInputController)
            {
                device_name = "Xbox";
                device_source = "One";

                switch (control.name)
                {
                    case "buttonSouth":
                        button_name = "Button_South";
                        break;
                    case "buttonEast":
                        button_name = "Button_East";
                        break;
                    case "buttonWest":
                        button_name = "Button_West";
                        break;
                    case "buttonNorth":
                        button_name = "Button_North";
                        break;
                }
            }

            if (string.IsNullOrEmpty(device_name)) return (null, null);

            return ($"{device_name}UI", $"{device_name}_{device_source}_{button_name}");
        }

        private async Task<(Sprite, Sprite, Sprite, Sprite, Sprite)> LoadAllSprites(InputDevice device,
            InputControl control, bool isKeyboard, CancellationToken token)
        {
            string normalAddr, downAddr, downLoadingAddr, upAddr, glyphAddr = null;

            if (isKeyboard)
            {
                var atlas = DeriveUIPath + "KeyUI";
                normalAddr = $"{atlas}[Keyboard_Key_Normal]";
                downAddr = $"{atlas}[Keyboard_Key_Down]";
                downLoadingAddr = $"{atlas}[Keyboard_Key_Down_Loading]";
                upAddr = $"{atlas}[Keyboard_Key_Up]";
                glyphAddr = $"{atlas}[Keyboard_Glyph_{control.name.ToUpper()}]";
            }
            else
            {
                var (atlas, base_name) = GetControllerSpriteInfo(device, control);
                if (string.IsNullOrEmpty(atlas)) return (null, null, null, null, null);
                atlas = DeriveUIPath + atlas;
                normalAddr = $"{atlas}[{base_name}_Normal]";
                downAddr = $"{atlas}[{base_name}_Down]";
                downLoadingAddr = $"{atlas}[{base_name}_Down_Loading]";
                upAddr = $"{atlas}[{base_name}_Up]";
            }

            var normalTask = LoadSpriteAsync(normalAddr, token);
            var downTask = LoadSpriteAsync(downAddr, token);
            var downLoadingTask = LoadSpriteAsync(downLoadingAddr, token);
            var upTask = LoadSpriteAsync(upAddr, token);
            var glyphTask = isKeyboard ? LoadSpriteAsync(glyphAddr, token) : Task.FromResult<Sprite>(null);

            await Task.WhenAll(normalTask, downTask, downLoadingTask, upTask, glyphTask);

            return (normalTask.Result, downTask.Result, downLoadingTask.Result, upTask.Result, glyphTask.Result);
        }

        private async Task<Sprite> LoadSpriteAsync(string address, CancellationToken token)
        {
            if (string.IsNullOrEmpty(address)) return null;

            if (sprite_cache_.TryGetValue(address, out var sprite)) return sprite;

            var handle = Addressables.LoadAssetAsync<Sprite>(address);
            load_handles_.Add(handle);

            await handle.Task.ContinueWith(_ => { }, token);

            token.ThrowIfCancellationRequested();

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                sprite_cache_[address] = handle.Result;
                return handle.Result;
            }

            Debug.LogWarning($"Failed to load sprite at address: {address}");
            are_sprites_ready_ = false;
            return null;
        }

        private void ReleaseHandles()
        {
            foreach (var handle in load_handles_)
                if (handle.IsValid())
                    Addressables.Release(handle);

            load_handles_.Clear();
            normal_sprite_ = down_sprite_ = up_sprite_ = null;
        }
    }
}