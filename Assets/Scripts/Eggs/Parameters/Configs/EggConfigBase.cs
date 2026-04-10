using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Eggs {
    [Serializable, HideLabel, InlineProperty]
    public abstract class EggConfigBase {
        [field: SerializeField]
        public int maxCount { get; private set; }
        [field: SerializeField]
        public EggType type { set; get; }
        
        [field: SerializeField]
        public EggView view { get; set; }
        
        [field: SerializeField]
        public int health { get; private set; }
        
        [field: SerializeField]
        public int reward { get; private set; }
    }
}