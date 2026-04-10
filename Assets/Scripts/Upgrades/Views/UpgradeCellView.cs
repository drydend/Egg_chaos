using System;
using Economy;
using InkosTools.Animations;
using Newtonsoft.Json;
using Sirenix.OdinInspector;
using TinyMVC.Boot;
using TinyMVC.Views;
using TinyReactive;
using TinyServices.Windows;
using TinyUtilities;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Upgrades.Models;
using Upgrades.Parameters;

namespace Upgrades.Views {
    [SelectionBase]
    public class UpgradeCellView : WindowComponentBehaviour, IUnload, IPointerEnterHandler, IPointerExitHandler {
        public UpgradeModel.State defaultState = UpgradeModel.State.Hidden;
        
        
        [OnValueChanged(nameof(UpdateIcons)), InlineEditor, Required]
        public UpgradeBase upgrade;
        
        public bool isLowTooltip;
        public RectTransform viewport;
        public RectTransform thisTransform;
        public ToolTip toolTip;
        public ParticleSystem openParticle;
        public DoAnimation openAnimation;
        public Image[] icons;
        public TextMeshProUGUI[] cost;
        
        public GameObject availableState;
        public GameObject unavailableState;
        public GameObject openState;
        public Button upgradeButton;
        public string key;
        
        private UpgradeModel _model;
        private EconomyModel _economy;
        
        public void Construct(UpgradeModel model) {
            _model = model;
            ProjectContext.data.Get(out _economy);
            
            for (int i = 0; i < icons.Length; i++) {
                icons[i].sprite = model.data.icon;
            }
            
            for (int i = 0; i < cost.Length; i++) {
                cost[i].text = upgrade.goldCost.ToString();
            }
            
            upgradeButton.onClick.AddListener(model.buy.Send);
            UpdateState();
            _model.state.AddListener(UpdateState);
            _economy.gold.AddListener(OnGoldChanged);
        }
        
        public void Unload() {
            _model.state.RemoveListener(UpdateState);
            _economy.gold.RemoveListener(OnGoldChanged);
        }
        
        private void UpdateState() {
            switch (_model.state.value) {
                case UpgradeModel.State.Hidden:
                    gameObject.SetActive(false);
                    break;
                
                case UpgradeModel.State.Visible:
                    ToVisible();
                    break;
                
                case UpgradeModel.State.Open:
                    ToOpen();
                    break;
            }
        }
        
        public void OnPointerEnter(PointerEventData eventData) {
            float ratio = Screen.height / 1080f;
            Vector3 offset = isLowTooltip ? Vector3.down * 150f * ratio : Vector3.up * 150f * ratio;
            
            toolTip.Show(transform.position + offset, _model.data.upgrade.description);
        }
        
        public void OnPointerExit(PointerEventData eventData) {
            toolTip.Hide();
        }
        
        private void OnGoldChanged() {
            if (_model.state.value == UpgradeModel.State.Visible) {
                ToVisible();
            }
        }
        
        private void ToOpen() {
            gameObject.SetActive(true);
            ParticleSystem instance = Instantiate(openParticle, transform.position, Quaternion.identity, transform.parent);
            instance.Play();
            Destroy(instance.gameObject, 1f);
            
            unavailableState.SetActive(false);
            availableState.SetActive(false);
            openState.SetActive(true);
        }
        
        private void ToVisible() {
            if (!gameObject.activeSelf) {
                openAnimation.Play();
            }
            
            gameObject.SetActive(true);
            
            if (_economy.gold >= _model.data.goldCost) {
                availableState.SetActive(true);
                unavailableState.SetActive(false);
            } else {
                availableState.SetActive(false);
                unavailableState.SetActive(true);
            }
            
            openState.SetActive(false);
        }
        
        private void UpdateIcons() {
            for (int i = 0; i < icons.Length; i++) {
                icons[i].sprite = upgrade?.icon;
            }
        }
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            UpdateIcons();
            key = gameObject.GetInstanceID().ToString();
            base.Reset();
        }
    #endif
    }
}