using System;
using TinyMVC.Boot;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;
using UnityEngine;
using Upgrades.Models;

namespace Upgrades.Bind {
    public class ActiveUpgradesBind : Binder<ActiveUpgradesModel> {
        private UpgradesModel _upgrades;
        
        public ActiveUpgradesBind() {
            ProjectContext.data.Get(out _upgrades);
        }
        
        protected override void Bind(ActiveUpgradesModel model) {
            model.active = new ObservedList<UpgradeModel>();
        }
    }
}