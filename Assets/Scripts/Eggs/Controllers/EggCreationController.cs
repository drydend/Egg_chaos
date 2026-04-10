using System;
using System.Collections.Generic;
using Eggs.Binds;
using Eggs.Controllers.DestroyHandlers;
using Eggs.Models;
using Progression;
using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies;
using TinyMVC.Loop;
using TinyReactive;
using TinyReactive.Fields;
using UnityEngine;
using Utilities;
using Random = UnityEngine.Random;

namespace Eggs.Controllers {
    public class EggCreationController : IController, IApplyResolving, IUnload, ITick {
        private EggCreationModel _model;
        private DependencyPool<NestModel> _nests;
        private EggsProgressionModel _progression;
        
        private SoundsParameters _sounds;
        private List<EggConfigBase> _availableConfigs;
        private List<NestModel> _availableNests;
        private UnloadPool _unload;
        
        
        public EggCreationController() {
            ProjectContext.data.Get(out _sounds);
            ProjectContext.data.Get(out _model);
            ProjectContext.data.Get(out _progression);
            ProjectContext.data.Get(out _nests);
            
            _availableNests = new List<NestModel>();
            _availableConfigs = new List<EggConfigBase>(8);
            _unload = new UnloadPool();
        }
        
        public void Tick() {
            if (VoidEggDestroyHandler.isVoidActive) {
                return;
            }
            
            List<NestModel> nests = GetAvailableNests();
            
            if (nests.Count <= 0) {
                return;
            }
            
            _model.timeLeft.SubtractValue(Time.deltaTime);
            
            if(_model.timeLeft.value > 0) {
                return;
            }
            
            bool isAnySpawned = false;
            
            for (int i = 0; i < nests.Count && i < _model.spawnCount; i++) {
                int randomId = Random.Range(0, nests.Count);
                
                isAnySpawned = SpawnRandomEgg(nests[randomId]) || isAnySpawned;
                nests.RemoveAt(randomId);
            }
            
            if (isAnySpawned) {
                SoundService.Instance.PlaySound(_sounds.eggSpawn.sound, _sounds.eggSpawn.volume);
            }
            
            _model.timeLeft.Set(_model.respawnTime);
        }
        
        private List<NestModel> GetAvailableNests() {
            _availableNests.Clear();
            
            for (int i = 0; i < _nests.length; i++) {
                if (_nests[i].state.value == NestModel.State.Inactive) {
                    continue;
                }
                
                if (_nests[i].egg.value != null) {
                    continue;
                }
                
                _availableNests.Add(_nests[i]);
            }
            
            return _availableNests;
        }
        
        private bool SpawnRandomEgg(NestModel nest) {
            if (nest.egg.value != null) {
                return false;
            }
            
            if (!TryGetRandomAvailable(out EggConfigBase config)) {
                return false;
            }
            
            EggModel model = new EggBind(config).Bind();
            
            _progression.availableLeft[config.type] -= 1;
            nest.egg.Set(model);
            return true;
        }
        
        private bool TryGetRandomAvailable(out EggConfigBase config) {
            _availableConfigs.Clear();
            
            for (int i = 0; i < _progression.eggs.Length; i++) {
                EggProgressionModel config1 = _progression.eggs[i];
                
                if (!config1.isAvailable.value) {
                    continue;
                }
                
                if (_progression.availableLeft[config1.config.type] <= 0) {
                    continue;
                }
                
                _availableConfigs.Add(config1.config);
            }
            
            if (_availableConfigs.Count <= 0) {
                config = null;
                return false;
            }
            
            config = _availableConfigs[Random.Range(0, _availableConfigs.Count)];
            return true;
        }
        
        public void ApplyResolving() {
            for (int i = 0; i < _nests.length; i++) {
                NestModel nest = _nests[i];
                nest.spawnEgg.AddListener(() => SpawnRandomEgg(nest), _unload);
            }
        }
        
        public void Unload() => _unload.Unload();
    }
}