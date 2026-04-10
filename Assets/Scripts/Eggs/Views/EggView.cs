using System;
using Eggs.Models;
using InkosTools.Animations;
using Sirenix.OdinInspector;
using TinyMVC.Views;
using TinyReactive;
using TinyUtilities;
using TinyUtilities.Extensions.Unity;
using UnityEngine;

namespace Eggs {
    public class EggView : View, IConstruct<EggModel>, IUnload {
        public GameObject[] cracks;
        public DoAnimation hitAnimation;
        public DoAnimation appearAnimation;
        public ParticleSystem destroyParticle;
        
        [ShowInInspector, HideInEditorMode]
        public EggModel model { get; private set; }
        
        public void Construct(EggModel model) {
            this.model = model;
            
            OnCurrentHealthChanged(model.currentHealth, model.currentHealth);
            model.currentHealth.AddListener(OnCurrentHealthChanged);
        }
        
        public void Unload() {
            model.currentHealth.RemoveListener(OnCurrentHealthChanged);
        }
        
        private void OnCurrentHealthChanged(int previousHealth, int currentHealth) {
            if (previousHealth > currentHealth) {
                hitAnimation.Play();
            }
            
            float percent = 1 - (float)currentHealth / model.health.value;
            
            if (percent <= 0) {
                cracks.SetActive(false);
                return;
            }
            
            cracks.SetActive(false);
            
            int crackId = MathfUtility.RoundToInt(Mathf.Lerp(0, cracks.Length, percent));
            
            cracks[Mathf.Clamp(crackId, 0, cracks.Length - 1)].SetActive(true);
        }
    }
}