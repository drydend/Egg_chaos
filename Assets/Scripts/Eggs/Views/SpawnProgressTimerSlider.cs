using System;
using Eggs.Models;
using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyMVC.Views;
using TinyReactive;
using UnityEngine;
using UnityEngine.UI;

namespace Eggs {
    public class SpawnProgressTimerSlider : View, IApplyResolving, IUnload {
        public Slider slider;
        private EggCreationModel _creation;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _creation);
            OnTimeLeftChanged();
            _creation.timeLeft.AddListener(OnTimeLeftChanged);
        }
        
        public void Unload() {
            _creation.timeLeft.RemoveListener(OnTimeLeftChanged);
        }
        
        private void OnTimeLeftChanged() {
            float t = Mathf.Clamp01(_creation.timeLeft.value / _creation.respawnTime);
            
            slider.value = t;
        }
    }
}