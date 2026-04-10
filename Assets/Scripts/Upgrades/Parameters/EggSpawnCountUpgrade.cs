using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Upgrades.Parameters {
    [Serializable, HideLabel, InlineProperty]
    public class EggSpawnCountUpgrade : IUpgrade {
        [field: SerializeField]
        public int additionalCount { get; set; }
        
        [field: SerializeField]
        public string description { get; set; }
    }
}