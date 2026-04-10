using TinyMVC.Dependencies;
using UnityEngine;
using Upgrades.Views;

namespace Upgrades.Parameters {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class UpgradeParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public UpgradeMenuView upgradeMenu;
        
        private const string _PATH = nameof(UpgradeParameters);
        
        public static UpgradeParameters LoadFromResources() => Resources.Load<UpgradeParameters>(_PATH);
    }
}

