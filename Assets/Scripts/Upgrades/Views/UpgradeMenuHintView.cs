using System;
using InkosTools.Animations;
using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyMVC.Views;
using TinyReactive;
using Upgrades.Models;

namespace Upgrades.Views {
    public class UpgradeMenuHintView : View, IApplyResolving ,IUnload {
        public DoAnimation upgradeHintAnimation;
        private UpgradesModel _upgrades;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _upgrades);
            
            _upgrades.hasHint.AddListener(OnHintStateChanged);
        }
        
        public void Unload() {
            _upgrades.hasHint.RemoveListener(OnHintStateChanged);
        }
        
        private void OnHintStateChanged(bool value) {
            if (value) {
                upgradeHintAnimation.Play();
            } else {
                upgradeHintAnimation.ResetState();
            }
        }
    }
}