using System;
using System.Collections;
using Characters.Weapons.Data;
using DG.Tweening;
using UI.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    public class WeaponDisplayPanel : MonoBehaviour
    {
        [Header("卡片引用")] [SerializeField] private WeaponInfoCard new_weapon_card_;
        [SerializeField] private WeaponInfoCard current_left_weapon_card_;
        [SerializeField] private WeaponInfoCard current_right_weapon_card_;

        [Header("导航按钮")] [SerializeField] private Button left_arrow_button_;
        [SerializeField] private Button right_arrow_button_;
        [SerializeField] private GameObject downward_arrow_;

        [Header("动画设置")] [SerializeField] private RectTransform new_weapon_section_;
        [SerializeField] private float tween_duration_ = 0.2f;
        [SerializeField] private float swap_animator_duration_ = 0.2f;
        
        [Header("事件通讯")]
        [SerializeField] private WeaponSwapStateChannel_SO state_channel_;

        private Vector3 initial_new_weapon_section_pos_;
        private Vector3 initial_left_card_pos_;
        private Vector3 initial_right_card_pos_;
        private Vector3 initial_new_card_pos_;
        private Vector3 initial_new_card_center_, initial_left_card_center_, initial_right_card_center_;
        [SerializeField]private bool positions_recorded_ = false;

        private bool is_animating_ = false;

        private void OnEnable()
        {
            left_arrow_button_.onClick.AddListener(()=>RequestSlotSelection(0));
            right_arrow_button_.onClick.AddListener(()=>RequestSlotSelection(1));

            if (state_channel_)
            {
                state_channel_.OnStateChanged += HandleStateChanged;
                state_channel_.OnSlotSelected += HandleSlotSelected;
            }
        }

        private void OnDisable()
        {
            left_arrow_button_.onClick.RemoveListener(()=>RequestSlotSelection(0));
            right_arrow_button_.onClick.RemoveListener(()=>RequestSlotSelection(1));

            if (state_channel_)
            {
                state_channel_.OnStateChanged -= HandleStateChanged;
                state_channel_.OnSlotSelected -= HandleSlotSelected;
            }
        }

        public void Initialize(WeaponData_SO new_weapon, WeaponData_SO left_weapon, WeaponData_SO right_weapon)
        {
            new_weapon_card_.Populate(new_weapon);
            current_left_weapon_card_.Populate(left_weapon);
            current_right_weapon_card_.Populate(right_weapon);
            
            Canvas.ForceUpdateCanvases();

            if (!positions_recorded_)
            {
                RecordInitialPositions();
            }
            else
            {
                ResetAllPositions();
            }
            
            downward_arrow_.SetActive(false);
        }

        public void ResetAllPositions()
        {
            if (!positions_recorded_)
            {
                return;
            }

            new_weapon_section_.position = initial_new_weapon_section_pos_;
            current_left_weapon_card_.transform.position = initial_left_card_pos_;
            current_right_weapon_card_.transform.position = initial_right_card_pos_;
            new_weapon_card_.transform.position = initial_new_card_pos_;
            
            left_arrow_button_.gameObject.SetActive(true);
            right_arrow_button_.gameObject.SetActive(true);
            downward_arrow_.SetActive(false);
        }

        private void RecordInitialPositions()
        {
            initial_new_weapon_section_pos_ = new_weapon_section_.position;
            initial_new_card_pos_ = new_weapon_card_.transform.position;
            initial_left_card_pos_ = current_left_weapon_card_.transform.position;
            initial_right_card_pos_ = current_right_weapon_card_.transform.position;
            
            initial_new_card_center_ = GetWorldCenter(new_weapon_card_.GetComponent<RectTransform>());
            initial_left_card_center_=GetWorldCenter(current_left_weapon_card_.GetComponent<RectTransform>());
            initial_right_card_center_=GetWorldCenter(current_right_weapon_card_.GetComponent<RectTransform>());
            positions_recorded_ = true;
        }

        private Vector3 GetWorldCenter(RectTransform rect_transform)
        {
            var corners = new Vector3[4];
            rect_transform.GetWorldCorners(corners);
            return (corners[0] + corners[2]) * 0.5f;
        }

        private void HandleSlotSelected(int obj)
        {
            // TODO:当选中该槽的时候额外效果，可以在这里设定
        }

        private void HandleStateChanged(WeaponSwapState new_state)
        {
            switch (new_state)
            {
                case WeaponSwapState.kChoosing:
                    AnimateToChoosingState();
                    break;
                case WeaponSwapState.kConfirmingLeft:
                    AnimateToSlot(0);
                    break;
                case WeaponSwapState.kConfirmingRight:
                    AnimateToSlot(1);
                    break;
            }
        }

        private void AnimateToSlot(int slot_index)
        {
            if (!positions_recorded_)
            {
                return;
            }
            var target_center=slot_index==0?initial_left_card_center_:initial_right_card_center_;
            var delta_x=target_center.x-initial_new_card_center_.x;
            var target_pos=initial_new_weapon_section_pos_+new Vector3(delta_x, 0, 0);
            new_weapon_section_.DOMove(target_pos, tween_duration_).SetUpdate(true);
            
            downward_arrow_.SetActive(true);
            Vector3 arrow_pos = new Vector3(target_center.x, (initial_new_card_center_.y + target_center.y) / 2.0f,
                initial_new_card_center_.z);

            downward_arrow_.transform.position = arrow_pos;
            downward_arrow_.transform.localScale=Vector3.one*0.5f;
            var downward_arrow_canvas_group=downward_arrow_.GetComponent<CanvasGroup>();
            downward_arrow_canvas_group.alpha = 0;

            downward_arrow_.transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack).SetUpdate(true);
            downward_arrow_canvas_group.DOFade(1f, 0.2f).SetUpdate(true);

            var arrow_button = slot_index == 0 ? left_arrow_button_ : right_arrow_button_;
            EventSystem.current.SetSelectedGameObject(arrow_button.gameObject);
        }

        public IEnumerator ExecuteSwapAnimation(int slot)
        {
            is_animating_ = true;

            var old_weapon_card = slot == 0 ? current_left_weapon_card_ : current_right_weapon_card_;
            var new_card_current_center = GetWorldCenter(new_weapon_card_.GetComponent<RectTransform>());
            var old_card_current_center = GetWorldCenter(old_weapon_card.GetComponent<RectTransform>());
            var delta = old_card_current_center - new_card_current_center;

            new_weapon_card_.transform.DOBlendableMoveBy(delta, swap_animator_duration_).SetEase(Ease.OutCubic)
                .SetUpdate(true);
            old_weapon_card.transform.DOBlendableMoveBy(-delta, swap_animator_duration_).SetEase(Ease.OutCubic)
                .SetUpdate(true);

            yield return new WaitForSecondsRealtime(swap_animator_duration_);
            is_animating_ = false;
        }

        private void AnimateToChoosingState()
        {
            if (!positions_recorded_)
            {
                return;
            }
            new_weapon_section_.DOMove(initial_new_weapon_section_pos_, tween_duration_).SetUpdate(true);
            downward_arrow_.SetActive(false);
        }

        private void RequestSlotSelection(int i)
        {
            if (is_animating_||state_channel_==null)
            {
                return;
            }
            
            state_channel_.NotifySlotSelected(i);
        }
    }
}
