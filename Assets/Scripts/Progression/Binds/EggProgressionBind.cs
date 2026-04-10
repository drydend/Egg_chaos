using System;
using Eggs;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;

namespace Progression.Binds {
    public class EggProgressionBind : Binder<EggProgressionModel> {
        private readonly EggConfigBase _config;
        
        public EggProgressionBind(EggConfigBase config) {
            _config = config;
        }
        
        protected override void Bind(EggProgressionModel model) {
            model.config = _config;
            model.isAvailable = new Observed<bool>();
        }
    }
}