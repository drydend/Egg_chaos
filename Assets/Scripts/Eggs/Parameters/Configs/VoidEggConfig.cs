using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Eggs {
    [Serializable, HideLabel, InlineProperty]
    public class VoidEggConfig : EggConfigBase {
        [field: SerializeField]
        public ParticleSystem effect { get; private set; }
    }
}