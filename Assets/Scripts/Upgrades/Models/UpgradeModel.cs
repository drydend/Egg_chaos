using TinyMVC.Dependencies;
using TinyReactive.Fields;
using UnityEngine.Rendering;
using Upgrades.Parameters;

namespace Upgrades.Models {
    public class UpgradeModel : IDependency {
        public UpgradeBase data;
        
        public string key;
        public Observed<State> state;
        public Observed<bool> hasHint;
        public Observed<HitState> hintState;
        
        public enum HitState {
            Available,
            Seen
        }
        
        public InputListener buy;
        
        public enum State {
            Hidden,
            Visible,
            Open,
        }
    }
}