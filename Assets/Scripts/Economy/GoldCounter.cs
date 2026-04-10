using System;
using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyMVC.Views;
using TinyReactive;
using TMPro;
using UnityEngine;

namespace Economy {
    public class GoldCounter : View, IApplyResolving, IUnload {
        public GolfAddEffect addEffect;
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
            if (previous < gold) {
                GolfAddEffect effect = Instantiate(addEffect, transform.position, Quaternion.identity, transform);
                effect.Play(gold - previous);
            }
            
            counter.text = gold.ToString();
        }
    }
}