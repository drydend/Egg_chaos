using System;
using Eggs.Models;
using Progression;
using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies;
using TinyMVC.Loop;
using TinyReactive;
using TinyReactive.Fields;
using TinyServices.Audio;
using TinyUtilities.UIEffects;
using UnityEngine;
using Upgrades.Models;
using Upgrades.Parameters;

namespace Upgrades.Controllers {
    public class ActiveUpgradesController : IController, IApplyResolving, IUnload, IBeginPlay {
        private UpgradesModel _upgrades;
        private ActiveUpgradesModel _active;
        
        private EggCreationModel _creation;
        private AttackModel _attack;
        
        private EggsProgressionModel _eggs;
        
        private DependencyPool<NestModel> _nests;
        
        public ActiveUpgradesController() {
            ProjectContext.data.Get(out _upgrades);
            ProjectContext.data.Get(out _active);
            ProjectContext.data.Get(out _attack);
            ProjectContext.data.Get(out _eggs);
            ProjectContext.data.Get(out _nests);
            ProjectContext.data.Get(out _creation);
        }
        
        public void ApplyResolving() {
            _active.active.AddOnAddListener(ApplyUpgrade);
        }
        
        public void BeginPlay() {
            for (int i = 0; i < _active.active.count; i++) {
                ApplyUpgrade(_active.active[i]);
            }
        }
        
        public void Unload() {
            _active.active.RemoveOnAddListener(ApplyUpgrade);
        }
        
        private void ApplyUpgrade(UpgradeModel model) {
            switch (model.data.upgrade) {
                case MouseDamageUpgrade mouseDamageUpgrade: _attack.damage.AddValue(mouseDamageUpgrade.damage); break;
                
                case NewEggUpgrade newEggUpgrade: _eggs.GetEggProgression(newEggUpgrade.egg).isAvailable.Set(true); break;
                
                case NewSpotUpgrade newSpotUpgrade:
                    for (int i = 0; i < newSpotUpgrade.newSpotsCount; i++) {
                        if (_nests.TryGetNextInactive(out NestModel spot)) {
                            spot.state.Set(NestModel.State.Active);
                        } else {
                            break;
                        }
                    }
                    
                    break;
                
                case EggCooldownUpgrade cooldownUpgrade:
                    Debug.Log("Cooldown upgrade");
                    _creation.respawnTime = Mathf.Max(0.1f, _creation.respawnTime - cooldownUpgrade.cooldown);
                    break;
                
                case EggSpawnCountUpgrade spawnCount:
                    _creation.spawnCount += spawnCount.additionalCount;
                    break;
                
                case EggValueUpgrade eggValueUpgrade:
                    _eggs.rewardMultiplier.AddValue(eggValueUpgrade.multiplier);
                    break;
                
            }
        }
    }
}