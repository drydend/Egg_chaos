using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Upgrades.Parameters {
    [Serializable, HideLabel, InlineProperty]
    public class EggValueUpgrade : IUpgrade {
        [field: SerializeField]
        public float multiplier { get; set; }
        
        [field: SerializeField]
        public string description { get; set; }
    }
}