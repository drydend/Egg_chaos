using TinyMVC.Dependencies;
using TinyReactive.Fields;

namespace Economy {
    public class EconomyModel : IDependency {
        public Observed<int> gold;
    }
}