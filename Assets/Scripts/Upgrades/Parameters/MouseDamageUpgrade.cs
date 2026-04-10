using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Upgrades.Parameters {
    [Serializable, HideLabel, InlineProperty]
    public class MouseDamageUpgrade : IUpgrade {
        [field: SerializeField]
        public int damage { get; private set; }
        
        [field: SerializeField]
        public string description { get; private set; }
    }
}