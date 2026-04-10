using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Economy;
using Eggs.Models;
using ProjectExtensions;
using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyMVC.Modules.Pause;
using TinyReactive.Fields;
using UnityEngine;
using Utilities;

namespace Eggs.Controllers.DestroyHandlers {
    public class VoidEggDestroyHandler : EggDestroyHandler {
        public static bool isVoidActive;
        
        private readonly DependencyPool<NestModel> _nests;
        private readonly VoidEggConfig _config;
        private readonly SoundsParameters _sounds;
        
        public VoidEggDestroyHandler(DependencyPool<NestModel> nests, NestModel nest, EggModel egg, EconomyModel economy, VoidEggConfig config) : base(nest, egg, economy) {
            _nests = nests;
            _config = config;
            ProjectContext.data.Get(out _sounds);
        }
        
        protected override void OnDestroy() {
            if (isVoidActive) {
                return;
            }
            
            isVoidActive = true;
            Process().Forget();
            SoundService.Instance.PlaySound(_sounds.meteorFly);
        }
        
        private async UniTask Process() {
            ParticleSystem effect = Object.Instantiate(_config.effect, _nest.view.eggParent.transform.position + Vector3.up * 0.3f, Quaternion.identity);
            effect.Play();
            Object.Destroy(effect.gameObject, 5f);
            
            await UniTask.Delay(1500, true);
            
            List<NestModel> eggs = _nests.GetNestsWithEggsInScaledRadius(_nest.view.transform.position, 999999f);
            
            for (int i = 0; i < eggs.Count; i++) {
                NestModel nest = eggs[i];
                
                if (nest.egg.value == null) {
                    continue;
                }
                
                if (nest.egg.value.currentHealth == 0) {
                    continue;
                }
                
                nest.egg.value.currentHealth.SubtractValueLimit(nest.egg.value.currentHealth);
            }
            
            await UniTask.Delay(3000, true);
            isVoidActive = false;
        }
    }
}