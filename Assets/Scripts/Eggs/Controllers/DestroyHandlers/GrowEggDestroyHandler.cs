using System.Collections.Generic;
using Economy;
using Eggs.Models;
using ProjectExtensions;
using TinyMVC.Dependencies;
using TinyReactive.Fields;
using UnityEngine;

namespace Eggs.Controllers.DestroyHandlers {
    public class GrowEggDestroyHandler : EggDestroyHandler {
        private readonly DependencyPool<NestModel> _nests;
        private readonly GrowEggConfig _config;
        
        public GrowEggDestroyHandler(DependencyPool<NestModel> nests, NestModel nest, EggModel egg, EconomyModel economy, GrowEggConfig config) : base(nest, egg, economy) {
            _nests = nests;
            _config = config;
        }
        
        protected override void OnDestroy() {
            List<NestModel> nests = _nests.GetEmptyNestsInScaledRadius(_nest.view.transform.position, 1.1f);
            
            nests = nests.GetRandomAllUnique(_config.count);
            
            for (int i = 0; i < nests.Count; i++) {
                NestModel nest = nests[i];
                nest.spawnEgg.Send();
                
                ParticleSystem effect = Object.Instantiate(_config.growParticle, nest.view.transform.position, Quaternion.identity);
                effect.Play();
                Object.Destroy(effect.gameObject, 5f);
            }
        }
    }
}