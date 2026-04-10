using TinyMVC.Dependencies;
using TinyMVC.Dependencies.Components;
using TinyReactive.Fields;

namespace Eggs.Models {
    public class NestModel : Model {
        public NestView view;
        public Observed<State> state;
        public Observed<EggModel> egg;
        public Observed<float> respawnTimeLeft;
        
        public InputListener spawnEgg;
        
        public enum State {
            Inactive,
            Active,
        }
    }
}