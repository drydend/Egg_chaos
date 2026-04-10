using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyReactive;
using TinyServices.Windows;
using TMPro;
using UnityEngine;

namespace Economy {
    public class GoldCounterWindow : WindowComponentBehaviour, IApplyResolving, IUnload {
        public TextMeshProUGUI counter;
        
        private EconomyModel _model;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out _model);
            
            OnGoldChanged(_model.gold, _model.gold);
            _model.gold.AddListener(OnGoldChanged);
        }
        
        public void Unload() {
            _model.gold.RemoveListener(OnGoldChanged);
        }
        
        private void OnGoldChanged(int previous, int gold) {
            counter.text = gold.ToString();
        }
    }
}