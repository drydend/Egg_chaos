using System;
using Eggs;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Upgrades.Parameters {
    [Serializable, HideLabel, InlineProperty]
    public class NewEggUpgrade : IUpgrade {
        [field: SerializeField]
        public EggType egg { get; private set; }
        
        [field: SerializeField]
        public string description { get; private set; }
    }
}