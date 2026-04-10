using System.Collections.Generic;
using Economy;
using Eggs.Models;
using ProjectExtensions;
using TinyMVC.Dependencies;
using UnityEngine;

namespace Eggs.Controllers.DestroyHandlers {
    public class MeteorEggDestroyHandler : EggDestroyHandler {
        private readonly DependencyPool<NestModel> _nests;
        private readonly MeteorEggConfig _config;
        
        public MeteorEggDestroyHandler(DependencyPool<NestModel> nests, NestModel nest, EggModel egg, EconomyModel economy, MeteorEggConfig config) : base(nest, egg, economy) {
            _nests = nests;
            _config = config;
        }
        
        protected override void OnDestroy() {
            List<NestModel> eggs = _nests.GetNestsWithEggsInScaledRadius(_nest.view.transform.position, 1.1f);
            
            NestModel target;
            
            if (eggs.Count > 0) {
                target = eggs.GetRandom();
            } else {
                target = _nest;
            }
            
            MeteorView meteor = Object.Instantiate(_config.meteor, target.view.transform.position + _config.meteor.direction * 20f, Quaternion.identity);
            meteor.Construct(target.view.transform.position);
        }
    }
}