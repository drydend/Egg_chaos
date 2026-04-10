using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Eggs {
    [Serializable, HideLabel, InlineProperty]
    public class GrowEggConfig : EggConfigBase {
        [field: SerializeField]
        public int count { get; set; }
        
        [field: SerializeField]
        public ParticleSystem growParticle { get; private set; }
        
        [field: SerializeField]
        public int size { get; private set; } = 1;
    }
}