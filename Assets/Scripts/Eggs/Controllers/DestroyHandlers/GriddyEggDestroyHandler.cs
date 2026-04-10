using System.Collections.Generic;
using Economy;
using Eggs.Models;
using TinyMVC.Dependencies;
using UnityEngine;

namespace Eggs.Controllers.DestroyHandlers {
    public class GriddyEggDestroyHandler : EggDestroyHandler {
        private readonly DependencyPool<NestModel> _nests;
        private readonly GreedyEggConfig _config;
        
        public GriddyEggDestroyHandler(DependencyPool<NestModel> nests, NestModel nest, EggModel egg, EconomyModel economy, GreedyEggConfig config) : base(nest, egg, economy) {
            _nests = nests;
            _config = config;
        }
        
        protected override int GetReward(int baseReward) {
            baseReward = base.GetReward(baseReward);
            List<NestModel> eggs = _nests.GetNestsWithEggsInScaledRadius(_nest.view.transform.position, _config.range);
            
            int additionalReward = Mathf.RoundToInt(baseReward + baseReward * eggs.Count * _config.multiplier);
            
            return additionalReward;
        }
        
        protected override void OnDestroy() { }
    }
}