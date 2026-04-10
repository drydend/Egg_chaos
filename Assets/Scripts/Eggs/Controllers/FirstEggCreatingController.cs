using Eggs.Binds;
using Eggs.Models;
using Progression;
using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies;
using TinyMVC.Loop;

namespace Eggs.Controllers {
    public class FirstEggCreatingController : IController, IBeginPlay {
        private readonly DependencyPool<NestModel> _nests;
        private readonly EggsProgressionModel _progression;
        
        public FirstEggCreatingController() {
            ProjectContext.data.Get(out _nests);
            ProjectContext.data.Get(out _progression);
        }
        
        public void BeginPlay() {
            _nests[0].state.Set(NestModel.State.Active);
            _nests[0].egg.Set(new EggBind(_progression.eggs[0].config).Bind());
        }
    }
}