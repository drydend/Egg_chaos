using System.Collections.Generic;
using Eggs;
using TinyMVC.Dependencies;
using TinyReactive.Fields;

namespace Progression {
    public class EggsProgressionModel : IDependency {
        public Observed<float> rewardMultiplier;
        
        public Dictionary<EggType, int> availableLeft;
        public EggProgressionModel[] eggs;
    }
}