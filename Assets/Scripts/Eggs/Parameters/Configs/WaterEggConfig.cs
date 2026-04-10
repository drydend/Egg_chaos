using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Eggs {
    [Serializable, HideLabel, InlineProperty]
    public class WaterEggConfig : EggConfigBase {
        [field: SerializeField]
        public float multiplier { get; private set; } = 2f;
    }
}