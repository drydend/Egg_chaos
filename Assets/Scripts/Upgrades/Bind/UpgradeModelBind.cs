using TinyMVC.Boot.Binding;
using TinyReactive.Fields;
using Upgrades.Models;
using Upgrades.Views;

namespace Upgrades.Bind {
    public class UpgradeModelBind : Binder<UpgradeModel> {
        private readonly UpgradeCellView _view;
        
        public UpgradeModelBind(UpgradeCellView view) {
            _view = view;
        }
        
        protected override void Bind(UpgradeModel model) {
            model.key = _view.key;
            model.data = _view.upgrade;
            model.state = new Observed<UpgradeModel.State>(_view.defaultState);
            
            model.hasHint = new Observed<bool>();
            model.hintState = new Observed<UpgradeModel.HitState>();
            model.buy = new InputListener();
        }
    }
}