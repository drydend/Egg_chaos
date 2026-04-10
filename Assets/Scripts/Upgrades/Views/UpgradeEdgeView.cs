using InkosTools.Animations;
using TinyMVC.Views;
using TinyReactive;
using TinyServices.Windows;
using UnityEngine;
using Upgrades.Models;

namespace Upgrades.Views {
    [SelectionBase]
    public class UpgradeEdgeView : WindowComponentBehaviour, IConstruct<UpgradeEdgeModel>, IUnload {
        public DoAnimation openAnimation;
        
        public UpgradeCellView from;
        public UpgradeCellView to;
        
        private UpgradeEdgeModel _model;
        
        public void Construct(UpgradeEdgeModel model) {
            _model = model;
            
            OnStateChanged(_model.state);
            _model.state.AddListener(OnStateChanged);
        }
        
        public void Unload() {
            _model.state.RemoveListener(OnStateChanged);
        }
        
        private void OnStateChanged(UpgradeEdgeModel.State state) {
            if (state == UpgradeEdgeModel.State.Active) {
                gameObject.SetActive(true);
                openAnimation.Play();
            } else {
                gameObject.SetActive(false);
            }
        }
    }
}