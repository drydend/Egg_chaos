using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Upgrades.Parameters {
    [Serializable, HideLabel, InlineProperty]
    public class EggCooldownUpgrade : IUpgrade {
        [field: SerializeField]
        public float cooldown { get; private set; }
        
        [field: SerializeField]
        public string description { get; set; }
    }
}