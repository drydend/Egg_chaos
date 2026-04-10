using System;
using System.Collections.Generic;
using Economy;
using Eggs.Models;
using ProjectExtensions;
using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyReactive.Fields;
using UnityEngine;
using Utilities;
using Object = UnityEngine.Object;

namespace Eggs.Controllers.DestroyHandlers {
    public class FireEggDestroyHandler : EggDestroyHandler {
        private readonly DependencyPool<NestModel> _nests;
        private readonly FireEggConfig _config;
        private readonly SoundsParameters _sounds;
        
        public FireEggDestroyHandler(DependencyPool<NestModel> nests, NestModel nest, EggModel egg, EconomyModel economy, FireEggConfig config) : base(nest, egg, economy) {
            _nests = nests;
            _config = config;
            ProjectContext.data.Get(out _sounds);
        }
        
        protected override void OnDestroy() {
            List<NestModel> eggs = _nests.GetNestsWithEggsInScaledRadius(_nest.view.transform.position, 1.1f);
            
            eggs = eggs.GetRandomAllUnique(_config.eggsCount);
            bool isHitAny = false;
            
            for (int i = 0; i < eggs.Count; i++) {
                NestModel nest = eggs[i];
                
                if (nest.egg.value.currentHealth == 0) {
                    continue;
                }
                
                nest.egg.value.currentHealth.SubtractValueLimit(_config.damage);
                
                ParticleSystem effect = Object.Instantiate(_config.flameParticle, nest.view.eggParent.transform.position, Quaternion.identity);
                effect.Play();
                Object.Destroy(effect.gameObject, 5f);
                isHitAny = true;
            }
            
            if (isHitAny) {
                SoundService.Instance.PlaySound(_sounds.fireEgg);
            }
        }
    }
}