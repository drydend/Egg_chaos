using System;
using System.Collections.Generic;
using Eggs;
using TinyMVC.Boot;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;

namespace Progression.Binds {
    public class EggProgressionsBind : Binder<EggsProgressionModel> {
        private EggsParameters _parameters;
        
        public EggProgressionsBind() {
            ProjectContext.data.Get(out _parameters);
        }
        
        protected override void Bind(EggsProgressionModel model) {
            model.rewardMultiplier = new Observed<float>(1);
            model.eggs = new EggProgressionModel[_parameters.configs.Length];
            model.availableLeft = new Dictionary<EggType, int>();
            
            for (int i = 0; i < _parameters.configs.Length; i++) {
                EggConfigBase config = _parameters.configs[i];
                model.eggs[i] = new EggProgressionBind(config).Bind();
                model.availableLeft[config.type] = config.maxCount;
            }
            
            model.eggs[0].isAvailable.Set(true);
        }
    }
}