using TinyMVC.Dependencies;
using TinyReactive.Fields;

namespace Eggs.Models {
    public class EggCreationModel : IDependency {
        public float respawnTime;
        public Observed<float> timeLeft;
        
        public int spawnCount;
    }
}