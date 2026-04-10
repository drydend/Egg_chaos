using System;
using Eggs.Models;
using TinyMVC.Boot;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;

namespace Eggs.Binds {
    public class EggCreationModelBind : Binder<EggCreationModel> {
        private readonly EggsParameters _parameters;
        
        public EggCreationModelBind() {
            ProjectContext.data.Get(out _parameters);
        }
        
        protected override void Bind(EggCreationModel model) {
            model.respawnTime = _parameters.defaultRespawnTime;
            
            model.timeLeft = new Observed<float>(model.respawnTime);
            model.spawnCount = 1;
        }
    }
}