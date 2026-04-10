using TinyMVC.Dependencies;
using TinyReactive.Fields;

namespace Upgrades.Models {
    public class ActiveUpgradesModel : IDependency {
        public ObservedList<UpgradeModel> active;
    }
}