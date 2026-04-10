using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Eggs {
    [Serializable, HideLabel, InlineProperty]
    public class FireEggConfig : EggConfigBase {
        [field: SerializeField]
        public ParticleSystem flameParticle { get; private set; }
        
        [field: SerializeField]
        public int eggsCount { get; private set; }
        
        [field: SerializeField]
        public int range { get; private set; }
        
        [field: SerializeField]
        public int damage { get; private set; }
    }
}