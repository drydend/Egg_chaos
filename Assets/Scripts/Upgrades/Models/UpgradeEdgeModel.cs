using TinyMVC.Dependencies;
using TinyReactive.Fields;

namespace Upgrades.Models {
    public class UpgradeEdgeModel : IDependency {
        public UpgradeModel from;
        public UpgradeModel to;
        
        public Observed<State> state;
        
        public enum State {
            Inactive,
            Active,
        }
    }
}