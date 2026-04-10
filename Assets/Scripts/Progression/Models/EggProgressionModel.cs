using Eggs;
using TinyMVC.Dependencies;
using TinyReactive.Fields;

namespace Progression {
    public class EggProgressionModel : IDependency {
        public EggConfigBase config;
        public Observed<bool> isAvailable;
        
    }
}