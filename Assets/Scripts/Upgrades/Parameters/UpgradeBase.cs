using TinyMVC.Dependencies;
using UnityEngine;

namespace Upgrades.Parameters {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class UpgradeBase : ScriptableObject {
        [field: SerializeField]
        public int goldCost { get; private set; }
        
        [field: SerializeField]
        public Sprite icon { get; private set; }
        
        [field: SerializeReference]
        public IUpgrade upgrade;
        
        private const string _PATH = nameof(UpgradeBase);
    }
}