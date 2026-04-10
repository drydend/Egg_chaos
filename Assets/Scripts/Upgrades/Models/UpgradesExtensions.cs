using Upgrades.Views;

namespace Upgrades.Models {
    public static class UpgradesExtensions {
        public static UpgradeModel GetUpgrade(this UpgradeModel[] all, UpgradeCellView view) {
            for (int i = 0; i < all.Length; i++) {
                if (all[i].key == view.key) {
                    return all[i];
                }
            }
            
            return null;
        }
        
    }
}