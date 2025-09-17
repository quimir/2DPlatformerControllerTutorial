using System;
using System.Collections;
using Audio;
using Audio.Data;
using UI;
using UnityEngine;

namespace Scenes.InteractiveObject
{
    public class Chest : MonoBehaviour,IInteractable
    {
        private SpriteRenderer spriteRenderer_;

        public Sprite open_sprite_;
        public Sprite closed_sprite_;
    
        public AudioDefination audio_defination_;

        public bool is_done_;

        private void Awake()
        {
            spriteRenderer_=GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            spriteRenderer_.sprite=is_done_?open_sprite_:closed_sprite_;
        }
        
        private IEnumerator FadeToOpen()
        {
            // 淡出
            for (float t = 0; t < 1; t += Time.deltaTime)
            {
                var c = spriteRenderer_.color;
                c.a = 1 - t;
                spriteRenderer_.color = c;
                yield return null;
            }

            spriteRenderer_.sprite = open_sprite_;

            // 淡入
            for (float t = 0; t < 1; t += Time.deltaTime)
            {
                var c = spriteRenderer_.color;
                c.a = t;
                spriteRenderer_.color = c;
                yield return null;
            }
        }


        public bool IsInteractive => !is_done_;

        public void TriggerAction()
        {
            if (!is_done_)
            {
                OpenChest();
            }
        }

        private void OpenChest()
        {
            StartCoroutine(FadeToOpen());
            is_done_ = true;
            audio_defination_.RaisePlayEvent();
        }
    }
}
