using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Eggs {
    [Serializable, HideLabel, InlineProperty]
    public class GreedyEggConfig : EggConfigBase {
        [field: SerializeField]
        public float range { get; private set; } = 1.1f;
        
        [field: SerializeField]
        public float multiplier { get; private set; } = 0.5f;
    }
}