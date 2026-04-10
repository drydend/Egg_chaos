using TinyMVC.Boot;
using TinyMVC.Controllers;
using TinyMVC.Dependencies;
using TinyReactive;
using TinyReactive.Fields;
using Upgrades.Models;

namespace Upgrades.Controllers {
    public class EdgesController : IController, IApplyResolving {
        private UpgradesModel _model;
        
        public EdgesController() {
            ProjectContext.data.Get(out _model);
        }
        
        private sealed class EdgeController : IController, IApplyResolving, IUnload {
            private readonly UpgradeEdgeModel _edge;
            
            public EdgeController(UpgradeEdgeModel edge) {
                _edge = edge;
            }
            
            public void ApplyResolving() {
                _edge.from.state.AddListener(OnStateChanged);
                _edge.to.state.AddListener(OnStateChanged);
            }
            
            public void Unload() {
                _edge.from.state.RemoveListener(OnStateChanged);
                _edge.to.state.RemoveListener(OnStateChanged);
            }
            
            private void OnStateChanged() {
                if (_edge.from.state.value == UpgradeModel.State.Open) {
                    _edge.state.TrySet(UpgradeEdgeModel.State.Active);
                    
                    if (_edge.to.state.value == UpgradeModel.State.Hidden) {
                        _edge.to.state.TrySet(UpgradeModel.State.Visible);
                    }
                }
                
                if (_edge.to.state.value == UpgradeModel.State.Open) {
                    _edge.state.TrySet(UpgradeEdgeModel.State.Active);
                    
                    if (_edge.from.state.value == UpgradeModel.State.Hidden) {
                        _edge.from.state.TrySet(UpgradeModel.State.Visible);
                    }
                }
            }
        }
        
        public void ApplyResolving() {
            for (int i = 0; i < _model.edges.Length; i++) {
                this.Connect(new EdgeController(_model.edges[i]));
            }
        }
    }
}