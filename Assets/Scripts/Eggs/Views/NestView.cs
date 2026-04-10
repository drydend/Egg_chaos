using System;
using Eggs.Models;
using TinyMVC.Dependencies;
using TinyMVC.Dependencies.Components;
using TinyMVC.Views;
using TinyReactive;
using UnityEngine;

namespace Eggs {
    [SelectionBase]
    public class NestView : View, IConstruct<NestModel>, IUnload {
        public ParticleSystem waterBuffParticle;
        
        public Transform eggParent;
        public GameObject active;
        public GameObject inactive;
        
        private NestModel _model;
        private EggView _eggView;
        
        
        public void Construct(NestModel model) {
            _model = model;
            
            OnStateChanged(_model.state);
            
            
            if (_model.egg.value != null) {
                _eggView = Instantiate(_model.egg.value.config.view, eggParent);
                _eggView.Construct(_model.egg);
                Connect(_eggView);
            }
            
            _model.egg.AddListener(OnEggChanged);
            _model.state.AddListener(OnStateChanged);
            
            _model.AddOnAddListener(OnAddComponent);
            _model.AddOnRemoveListener(OnRemoveComponent);
        }
        
        public void Unload() {
            _model.egg.RemoveListener(OnEggChanged);
            _model.state.RemoveListener(OnStateChanged);
            
            _model.RemoveOnAddListener(OnAddComponent);
            _model.RemoveOnRemoveListener(OnRemoveComponent);
        }
        
        private void OnAddComponent(ModelComponent component) {
            if (component is WaterMultiplierComponent) {
                waterBuffParticle.Play();
            }
        }
        
        private void OnRemoveComponent(ModelComponent component) {
            if (component is WaterMultiplierComponent) {
                waterBuffParticle.Stop();
            }
        }
        
        private void OnStateChanged(NestModel.State state) {
            if (state == NestModel.State.Active) {
                active.SetActive(true);
                inactive.SetActive(false);
            } else {
                active.SetActive(false);
                inactive.SetActive(true);
            }
        }
        
        private void OnEggChanged(EggModel model) {
            if (model == null && _eggView != null) {
                _eggView.Unload();
                var destroyParticle = Instantiate(_eggView.destroyParticle, _eggView.transform.position + Vector3.up * 0.5f, Quaternion.identity);
                destroyParticle.Play();
                Destroy(destroyParticle, 5f);
                
                Destroy(_eggView.gameObject);
            }
            
            if (model != null) {
                _eggView = Instantiate(model.config.view, eggParent);
                _eggView.Construct(model);
                _eggView.appearAnimation.Play();
                Connect(_eggView);
            }
        }
    }
}