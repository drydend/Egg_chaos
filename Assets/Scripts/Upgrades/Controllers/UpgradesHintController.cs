using System;
using Economy;
using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies;
using TinyMVC.Loop;
using TinyReactive;
using TinyReactive.Fields;
using TinyServices.Windows;
using Upgrades.Models;
using Upgrades.Views;

namespace Upgrades.Controllers {
    public class UpgradesHintController : IController, IApplyResolving, IUnload {
        private UpgradesModel _upgrades;
        private EconomyModel _economy;
        
        private class UpgradeController : IController, IInit, IUnload {
            private EconomyModel _economy;
            private UpgradeModel _upgrade;
            
            public UpgradeController(UpgradeModel upgrade, EconomyModel economy) {
                _upgrade = upgrade;
                _economy = economy;
                
            }
            
            public void Init() {
                OnMoneyChanged();
                _upgrade.state.AddListener(OnStateChanged);
                _economy.gold.AddListener(OnMoneyChanged);
            }
            
            public void Unload() {
                _upgrade.state.RemoveListener(OnStateChanged);
                _economy.gold.RemoveListener(OnMoneyChanged);
            }
            
            private void OnStateChanged() {
                if (_upgrade.state.value == UpgradeModel.State.Open) {
                    _upgrade.hasHint.TrySet(false);
                }
            }
            
            private void OnMoneyChanged() {
                if (_upgrade.state.value == UpgradeModel.State.Open) {
                    _upgrade.hasHint.TrySet(false);
                    return;
                }
                
                if (_upgrade.state.value == UpgradeModel.State.Hidden) {
                    _upgrade.hasHint.TrySet(false);
                    return;
                }
                
                if (_economy.gold >= _upgrade.data.goldCost) {
                    if (_upgrade.hintState.value == UpgradeModel.HitState.Available) {
                        _upgrade.hasHint.TrySet(true);
                    }
                } else {
                    _upgrade.hintState.Set(UpgradeModel.HitState.Available);
                    _upgrade.hasHint.TrySet(false);
                }
            }
        }
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _upgrades);
            ProjectContext.data.Get(out _economy);
            
            WindowsService.onShow.AddListener(OnWindowShow);
            
            _upgrades.hasHint.TrySet(IsAnyHas());
            
            for (int i = 0; i < _upgrades.upgrades.Length; i++) {
                _upgrades.upgrades[i].hasHint.AddListener(OnHintStateChanged);
                this.Connect(new UpgradeController(_upgrades.upgrades[i], _economy));
            }
        }
        
        
        public void Unload() {
            for (int i = 0; i < _upgrades.upgrades.Length; i++) {
                _upgrades.upgrades[i].hasHint.RemoveListener(OnHintStateChanged);
            }
        }
        
        private void OnWindowShow(WindowBehavior value) {
            if (value is UpgradeMenuView) {
                for (int i = 0; i < _upgrades.upgrades.Length; i++) {
                    _upgrades.upgrades[i].hintState.TrySet(UpgradeModel.HitState.Seen);
                }
                
                _upgrades.hasHint.TrySet(false);
            }
        }
        
        private void OnHintStateChanged(bool state) {
            if (state == false) {
                if (_upgrades.hasHint.value == false) {
                    return;
                }
            }
            
            if (state) {
                _upgrades.hasHint.TrySet(true);
            }
            
            _upgrades.hasHint.TrySet(IsAnyHas());
        }
        
        private bool IsAnyHas() {
            for (int i = 0; i < _upgrades.upgrades.Length; i++) {
                if (_upgrades.upgrades[i].hasHint.value) {
                    return true;
                }
            }
            
            return false;
        }
    }
}