using Eggs.Models;
using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies;
using TinyMVC.Loop;
using TinyReactive.Fields;
using TinyServices.Windows;
using UnityEngine;
using UnityEngine.InputSystem;
using Utilities;
using Object = UnityEngine.Object;

namespace Eggs.Controllers {
    public class MouseAttackController : IController, ITick {
        private DependencyPool<EggModel> _eggs;
        private float _latHitTime;
        private readonly AttackParameters _parameters;
        private readonly CameraModel _camera;
        private readonly SoundsParameters _sounds;
        private AttackModel _model;
        
        public MouseAttackController() {
            ProjectContext.data.Get(out _eggs);
            ProjectContext.data.Get(out _model);
            ProjectContext.data.Get(out _parameters);
            ProjectContext.data.Get(out _sounds);
            ProjectContext.data.Get(out _camera);
            _latHitTime = float.MinValue / 2;
        }
        
        public void Tick() {
            if (WindowsService.visibleCount > 0) {
                return;
            }
            
            if (Mouse.current.leftButton.wasPressedThisFrame) {
                if (Time.time - _latHitTime > _parameters.cooldown) {
                    Attack();
                    _latHitTime = Time.time;
                }
                
            }
        }
        
        private void Attack() {
            Vector2 mousePos = _camera.camera.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            Collider2D col = Physics2D.OverlapPoint(mousePos);
            
            if (col != null && col.gameObject.TryGetComponent(out EggView egg)) {
                if (egg.model.currentHealth > 0) {
                    egg.model.currentHealth.SubtractValueLimit(_model.damage, 0);
                }
                
                ParticleSystem effectInstance = Object.Instantiate(_parameters.eggHitEffect, mousePos, Quaternion.identity);
                effectInstance.Play();
                Object.Destroy(effectInstance.gameObject, 0.5f);
                
                SoundService.Instance.PlaySound(_sounds.mouseHitEgg.sound, _sounds.mouseHitEgg.volume);
            } else {
                ParticleSystem effectInstance = Object.Instantiate(_parameters.groundHitEffect, mousePos, Quaternion.identity);
                effectInstance.Play();
                Object.Destroy(effectInstance.gameObject, 0.5f);
                SoundService.Instance.PlaySound(_sounds.mouseHitGround.sound, _sounds.mouseHitGround.volume);
            }
        }
    }
}