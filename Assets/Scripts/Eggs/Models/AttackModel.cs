using TinyMVC.Dependencies;
using TinyReactive.Fields;

namespace Eggs.Models {
    public class AttackModel : IDependency {
        public Observed<int> damage;
    }
}