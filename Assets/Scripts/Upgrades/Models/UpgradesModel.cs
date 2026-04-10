using TinyMVC.Dependencies;
using TinyReactive.Fields;
using UnityEngine.Rendering;

namespace Upgrades.Models {
    public class UpgradesModel : IDependency {
        public UpgradeModel[] upgrades;
        public UpgradeEdgeModel[] edges;
        
        public Observed<bool> hasHint;
    }
}