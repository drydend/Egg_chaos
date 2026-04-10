using TinyMVC.Dependencies;
using TinyReactive.Fields;
using UnityEngine;

namespace Eggs.Models {
    public class EggModel : IDependency {
        public EggConfigBase config;
        
        
        public Observed<int> health;
        public Observed<int> currentHealth;
        
        public InputListener destroy;
    }
}