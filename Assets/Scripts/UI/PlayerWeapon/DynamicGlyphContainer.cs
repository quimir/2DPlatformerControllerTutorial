using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

namespace UI.PlayerWeapon
{
    [RequireComponent(typeof(HorizontalLayoutGroup))]
    public class DynamicGlyphContainer : MonoBehaviour
    {
        [Tooltip("用于生成图标的Image预制体")]
        public GameObject GlyphPrefab;

        private readonly List<Image> image_pool_ = new();
        private readonly List<AsyncOperationHandle<Sprite>> load_handles_ = new();
        private CanvasGroup canvas_group_;
        
        private CancellationTokenSource cancellation_token_source_;

        private void Awake()
        {
            canvas_group_ = GetComponent<CanvasGroup>();
            if (!canvas_group_)
            {
                canvas_group_=gameObject.AddComponent<CanvasGroup>();
            }
        }

        public async Task UpdateGlyphs(List<AssetReferenceSprite> glyph_references)
        {
            CancelOngoingTasks();
            
            cancellation_token_source_=new CancellationTokenSource();

            var token = cancellation_token_source_.Token;

            try
            {
                canvas_group_.DOFade(0, 0.15f);

                token.ThrowIfCancellationRequested();

                ReleaseAllGlyphs();
                image_pool_.ForEach(img => img.gameObject.SetActive(false));

                if (glyph_references == null || glyph_references.Count == 0)
                {
                    await canvas_group_.DOFade(1, 0.15f).AsyncWaitForCompletion();
                    return;
                }

                var load_tasks = new List<Task<Sprite>>(glyph_references.Count);

                foreach (var reference in glyph_references)
                {
                    var handle = reference.LoadAssetAsync<Sprite>();
                    load_handles_.Add(handle);
                    load_tasks.Add(handle.Task);
                }

                await Task.WhenAll(load_tasks);
                token.ThrowIfCancellationRequested();
                
                for (int i = 0; i < load_tasks.Count; i++)
                {
                    // 检查每个任务的结果
                    bool isSuccess = load_tasks[i].Status == TaskStatus.RanToCompletion && load_tasks[i].Result != null;

                    if (isSuccess)
                    {
                        Image img;
                        // 如果当前索引在池的范围内，则复用
                        if (i < image_pool_.Count)
                        {
                            img = image_pool_[i];
                        }
                        // 否则，池不够大，创建一个新的并加入池中
                        else
                        {
                            GameObject new_image_obj = Instantiate(GlyphPrefab, transform);
                            if (!new_image_obj.TryGetComponent<Image>(out var comp))
                            {
                                comp = new_image_obj.AddComponent<Image>();
                            }
                            img = comp;
                            image_pool_.Add(img);
                        }
                    
                        img.sprite = load_tasks[i].Result;
                        img.gameObject.SetActive(true);
                    }
                }

                await canvas_group_.DOFade(1, 0.15f).AsyncWaitForCompletion();
            }
            catch (OperationCanceledException)
            {
                ReleaseAllGlyphs();
            }
            catch (Exception e)
            {
                Debug.LogError($"An error occurred during glyph update: {e.Message}");
            }
        }

        private void CancelOngoingTasks()
        {
            if (cancellation_token_source_!=null)
            {
                cancellation_token_source_.Cancel();
                cancellation_token_source_.Dispose();
                cancellation_token_source_ = null;
            }
        }

        private void ReleaseAllGlyphs()
        {
            foreach (var handle in load_handles_)
            {
                if (handle.IsValid())
                {
                    Addressables.Release(handle);
                }
            }
            
            load_handles_.Clear();
        }
    }
}
