using TMPro;
using UnityEngine;

namespace Upgrades.Views {
    public class ToolTip : MonoBehaviour {
        public RectTransform thisTransform;
        public TextMeshProUGUI text;
        
        public void Show(Vector3 position, string description) {
            text.text = description;
            gameObject.SetActive(true);
            thisTransform.position = position;
        }
        
        public void Hide() {
            gameObject.SetActive(false);
        }
    }
}