using Economy;
using Eggs.Models;
using Progression;
using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies.Components;
using TinyMVC.Loop;
using TinyReactive;
using TinyReactive.Fields;
using UnityEngine;

namespace Eggs.Controllers.DestroyHandlers {
    public abstract class EggDestroyHandler : IController, IInit, IUnload {
        protected readonly NestModel _nest;
        protected readonly EggModel _egg;
        protected readonly EconomyModel _economy;
        protected readonly EggsProgressionModel _progression;
        
        public EggDestroyHandler(NestModel nest, EggModel egg, EconomyModel economy) {
            _nest = nest;
            _egg = egg;
            _economy = economy;
            ProjectContext.data.Get(out _progression);
            
        }
        
        public void Init() {
            _egg.currentHealth.AddListener(OnHealthChanged);
            _egg.destroy.AddListener(DestroyEgg);
        }
        
        public void Unload() {
            _egg.currentHealth.RemoveListener(OnHealthChanged);
            _egg.destroy.RemoveListener(DestroyEgg);
        }
        
        private void OnHealthChanged() {
            if (_egg.currentHealth.value <= 0) {
                _egg.destroy.Send();
            }
        }
        
        private void DestroyEgg() {
            _progression.availableLeft[_egg.config.type] += 1;
            
            int reward = Mathf.RoundToInt(_egg.config.reward * _progression.rewardMultiplier);
            _economy.gold.AddValue(GetReward(reward));
            
            _nest.egg.Set(null);
            
            OnDestroy();
        }
        
        protected virtual int GetReward(int baseReward) {
            if (_nest.TryGetComponent(out WaterMultiplierComponent water)) {
                _nest.RemoveComponent(water);
                return Mathf.RoundToInt(baseReward * water.multiplier);
            }
            
            return baseReward;
        }
        
        protected abstract void OnDestroy();
    }
}