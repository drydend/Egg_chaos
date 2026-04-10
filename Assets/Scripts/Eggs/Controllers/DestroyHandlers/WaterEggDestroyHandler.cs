using System;
using Economy;
using Eggs.Models;
using TinyMVC.Dependencies.Components;

namespace Eggs.Controllers.DestroyHandlers {
    public class WaterEggDestroyHandler : EggDestroyHandler {
        private readonly WaterEggConfig _config;
        
        public WaterEggDestroyHandler(NestModel nest, EggModel egg, EconomyModel economy, WaterEggConfig config) : base(nest, egg, economy) {
            _config = config;
        }
        
        protected override void OnDestroy() {
            if (!_nest.IsHaveComponent<WaterMultiplierComponent>()) {
                _nest.AddComponent(new WaterMultiplierComponent() {
                    multiplier = _config.multiplier
                });
            }
        }
    }
}