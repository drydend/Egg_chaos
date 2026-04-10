using System;
using System.Collections.Generic;
using Economy;
using Eggs.Controllers.DestroyHandlers;
using Eggs.Models;
using Progression;
using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies;
using TinyMVC.Loop;
using TinyReactive;
using TinyReactive.Fields;
using TinyUtilities;
using UnityEngine;

namespace Eggs.Controllers {
    public class EggDestroyController : IController, IApplyResolving, IUnload {
        private readonly DependencyPool<NestModel> _nests;
        private readonly Dictionary<EggModel, EggDestroyHandler> _controllers;
        private readonly EconomyModel _economy;
        private UnloadPool _unload;
        
        public EggDestroyController() {
            ProjectContext.data.Get(out _nests);
            ProjectContext.data.Get(out _economy);
            _controllers = new Dictionary<EggModel, EggDestroyHandler>();
            _unload = new UnloadPool();
        }
        
        public void ApplyResolving() {
            for (int i = 0; i < _nests.length; i++) {
                NestModel nest = _nests[i];
                nest.egg.AddListener((previous, current) => OnEggChanged(nest, previous, current), _unload);
            }
        }
        
        public void Unload() => _unload.Unload();
        
        private void OnEggChanged(NestModel nest, EggModel previous, EggModel current) {
            if (previous != null) {
                if (_controllers.TryGetValue(previous, out var controller)) {
                    this.Disconnect(controller);
                }
            }
            
            if (current != null) {
                EggDestroyHandler controller = CreateHandler(nest, current);
                this.Connect(controller);
                _controllers[current] = controller;
            }
        }
        
        private EggDestroyHandler CreateHandler(NestModel nest, EggModel model) {
            switch (model.config) {
                case FireEggConfig fireEggConfig:
                    return new FireEggDestroyHandler(_nests, nest, model, _economy, fireEggConfig);
                
                case GreedyEggConfig greedyEggConfig:
                    return new GriddyEggDestroyHandler(_nests, nest, model, _economy, greedyEggConfig);
                
                case GrowEggConfig growEggConfig:
                    return new GrowEggDestroyHandler(_nests, nest, model, _economy, growEggConfig);
                
                case MeteorEggConfig meteorEggConfig:
                    return new MeteorEggDestroyHandler(_nests, nest, model, _economy, meteorEggConfig);
                
                case PlainEggConfig plainEggConfig:
                    return new PlainEggDestroyHandler(nest, model, _economy);
                
                case VoidEggConfig voidEggConfig:
                    return new VoidEggDestroyHandler(_nests, nest, model, _economy, voidEggConfig);
                
                case WaterEggConfig waterEggConfig:
                    return new WaterEggDestroyHandler(nest, model, _economy, waterEggConfig);
            }
            
            return null;
        }
    }
}