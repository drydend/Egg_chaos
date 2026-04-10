using TinyMVC.Dependencies;
using UnityEngine;

namespace Eggs {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class AttackParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public float cooldown;
        
        [field: SerializeField]
        public int damage;
        
        [field: SerializeField]
        public ParticleSystem eggHitEffect;
        [field: SerializeField]
        public ParticleSystem groundHitEffect;
        
        
        private const string _PATH = nameof(AttackParameters);
        
        public static AttackParameters LoadFromResources() => Resources.Load<AttackParameters>(_PATH);
    }
}