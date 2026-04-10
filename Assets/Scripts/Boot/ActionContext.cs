using System;
using Economy;
using Eggs;
using Eggs.Binds;
using Eggs.Controllers;
using Progression.Binds;
using TinyMVC.Boot;
using TinyMVC.Boot.Contexts;
using TinyMVC.Boot.Empty;
using Upgrades.Bind;
using Upgrades.Controllers;
using Upgrades.Parameters;
using Utilities;

namespace Boot {
    public class ActionContext : SceneContext<ViewsEmptyContext> {
        private sealed class Controllers : ControllersContext {
            protected override void Create() {
                Add<EggDestroyController>();
                Add<MouseAttackController>();
                
                Add<FirstEggCreatingController>();
                
                Add<ActiveUpgradesController>();
                
                Add<EggCreationController>();
                
                Add<EdgesController>();
                Add<UpgradesHintController>();
                
                Add<UpgradesController>();
            }
        }
        
        private sealed class Models : ModelsContext {
            protected override void Bind() {
                Add(new UpgradesBind());
                
                Add(new MouseAttackBind());
                Add(new EconomyBind());
                Add(new ActiveEggsBind());
                Add(new EggProgressionsBind());
                Add(new CameraBind());
                Add(new EggCreationModelBind());
                
                Add(new NestsBind());
                Add(new ActiveUpgradesBind());
            }
        }
        
        private sealed class Parameters : ParametersContext {
            protected override void Create() {
                Add(UpgradeParameters.LoadFromResources());
                Add(NestParameters.LoadFromResources());
                Add(EggsParameters.LoadFromResources());
                Add(AttackParameters.LoadFromResources());
                Add(SoundsParameters.LoadFromResources());
            }
        }
        
        protected override ControllersContext CreateControllers() => new Controllers();
        
        protected override ModelsContext CreateModels() => new Models();
        
        protected override ParametersContext CreateParameters() => new Parameters();
    }
}