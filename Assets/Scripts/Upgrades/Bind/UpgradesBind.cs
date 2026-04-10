using System;
using TinyMVC.Boot;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;
using Upgrades.Models;
using Upgrades.Parameters;

namespace Upgrades.Bind {
    public class UpgradesBind : Binder<UpgradesModel> {
        private readonly UpgradeParameters _parameters;
        
        public UpgradesBind() {
            ProjectContext.data.Get(out _parameters);
        }
        
        protected override void Bind(UpgradesModel model) {
            model.upgrades = new UpgradeModel[_parameters.upgradeMenu.cells.Length]; 
            
            for (int upgradeId = 0; upgradeId < _parameters.upgradeMenu.cells.Length; upgradeId++) {
                model.upgrades[upgradeId] = new UpgradeModelBind(_parameters.upgradeMenu.cells[upgradeId]).Bind();
            }
            
            model.hasHint = new Observed<bool>();
            model.edges = new UpgradeEdgeModel[_parameters.upgradeMenu.edges.Length];
            
            for (int edgeId = 0; edgeId < _parameters.upgradeMenu.edges.Length; edgeId++) {
                model.edges[edgeId] = new EdgeBind(model.upgrades, _parameters.upgradeMenu.edges[edgeId]).Bind();
            }
        }
    }
}