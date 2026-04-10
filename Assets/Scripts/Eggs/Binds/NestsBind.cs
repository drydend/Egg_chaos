using Eggs.Models;
using TinyMVC.Boot;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;

namespace Eggs.Binds {
    public class NestsBind : DependencyPoolBinder<NestModel> {
        protected override int _count => _pool.length;
        private readonly NestViewPool _pool;
        private readonly EggsParameters _parameters;
        
        public NestsBind() {
            ProjectContext.data.Get(out _pool);
            ProjectContext.data.Get(out _parameters);
        }
        
        protected override void Bind(NestModel model, int index) {
            base.Bind(model, index);
            
            model.view = _pool[index];
            model.egg = new Observed<EggModel>();
            model.spawnEgg = new InputListener();
            model.state = new Observed<NestModel.State>(NestModel.State.Inactive);
            model.respawnTimeLeft = new Observed<float>(_parameters.defaultRespawnTime);
        }
    }
}