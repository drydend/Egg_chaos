using System;
using DG.Tweening;
using InkosTools.Animations;
using TinyUtilities;
using TMPro;
using UnityEngine;

namespace Economy {
    public class GolfAddEffect : MonoBehaviour {
        public TextMeshProUGUI counter;
        public RectTransform thisTransform;
        public float flyDuration;
        public float moveDistance;
        public DoAnimation dissolveAnimation;
        
        public void Play(int count) {
            counter.text = $"+{count}";
            thisTransform.DOLocalMove(thisTransform.localPosition + new Vector3(0, moveDistance, 0), flyDuration).SetUpdate(false);    
            dissolveAnimation.Play(DestroyEffect);
        }
        
        private void DestroyEffect() {
            Destroy(gameObject);
        }
    }
}