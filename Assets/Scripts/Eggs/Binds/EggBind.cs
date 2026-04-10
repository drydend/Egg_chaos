using Eggs.Models;
using Progression;
using TinyMVC.Boot;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;

namespace Eggs.Binds {
    public class EggBind : Binder<EggModel> {
        private readonly EggConfigBase _config;
        private readonly EggsProgressionModel _progression;
        
        public EggBind(EggConfigBase config) {
            _config = config;
            ProjectContext.data.Get(out _progression);
        }
        
        protected override void Bind(EggModel model) {
            model.config = _config;
            
            model.health = new Observed<int>(model.config.health);
            model.currentHealth = new Observed<int>(model.config.health);
            
            model.destroy = new InputListener();
        }
    }
}