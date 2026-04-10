using System;
using Economy;
using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies;
using TinyMVC.Loop;
using TinyReactive;
using TinyReactive.Fields;
using Upgrades.Models;

namespace Upgrades.Controllers {
    public class UpgradesController : IController, IApplyResolving {
        private UpgradesModel _model;
        private ActiveUpgradesModel _active;
        private EconomyModel _economy;
        
        public UpgradesController() {
            ProjectContext.data.Get(out _model);
            ProjectContext.data.Get(out _active);
            ProjectContext.data.Get(out _economy);
        }
        
        private class UpgradeController : IController, IInit, IUnload {
            private EconomyModel _economy;
            private UpgradeModel _model;
            private ActiveUpgradesModel _active;
            
            public UpgradeController(UpgradeModel model, EconomyModel economy, ActiveUpgradesModel active) {
                _model = model;
                _economy = economy;
                _active = active;
            }
            
            public void Init() {
                _model.buy.AddListener(Buy);
            }
            
            public void Unload() {
                _model.buy.RemoveListener(Buy);   
            }
            
            private void Buy() {
                if (_model.state.value == UpgradeModel.State.Open) {
                    return;
                }
                
                if (_economy.gold >= _model.data.goldCost) {
                    _economy.gold.SubtractValue(_model.data.goldCost);
                    _model.state.Set(UpgradeModel.State.Open);
                    _active.active.Add(_model);
                }
            }
        }
        
        public void ApplyResolving() {
            for (int upgradeId = 0; upgradeId < _model.upgrades.Length; upgradeId++) {
                this.Connect(new UpgradeController(_model.upgrades[upgradeId], _economy, _active));
            }
        }
    }
}