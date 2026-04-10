using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Eggs {
    [Serializable, HideLabel, InlineProperty]
    public class MeteorEggConfig : EggConfigBase {
        [field: SerializeField]
        public MeteorView meteor { get; private set; }
    }
}