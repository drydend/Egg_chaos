using TinyMVC.Boot.Binding;
using TinyReactive.Fields;
using Upgrades.Models;
using Upgrades.Views;

namespace Upgrades.Bind {
    public class EdgeBind : Binder<UpgradeEdgeModel> {
        private UpgradeModel[] _upgrades;
        private UpgradeEdgeView _view;
            
        public EdgeBind(UpgradeModel[] upgrades, UpgradeEdgeView view) {
            _upgrades = upgrades;
            _view = view;
        }
        
        protected override void Bind(UpgradeEdgeModel model) {
            model.from = _upgrades.GetUpgrade(_view.from);
            model.to = _upgrades.GetUpgrade(_view.to);
            
            model.state = new Observed<UpgradeEdgeModel.State>();
        }
    }
}