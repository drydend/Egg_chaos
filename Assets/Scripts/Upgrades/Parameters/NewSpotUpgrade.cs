using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Upgrades.Parameters {
    [Serializable, HideLabel, InlineProperty]
    public class NewSpotUpgrade : IUpgrade {
        [field: SerializeField]
        public int newSpotsCount { get; private set; }
        
        [field: SerializeField]
        public string description { get; private set; }
    }
}