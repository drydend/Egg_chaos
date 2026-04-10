using UnityEngine;
using UnityEngine.UI;

namespace Utilities {
    [RequireComponent(typeof(Button))]
    public class ButtonSoundEffect : MonoBehaviour {
        [SerializeField] private AudioClip clickSound;
        [SerializeField] private float volume = 1f;
        
        private Button button;
        
        private void Awake() {
            button = GetComponent<Button>();
            button.onClick.AddListener(PlaySound);
        }
        
        private void OnDestroy() {
            button.onClick.RemoveListener(PlaySound);
        }
        
        private void PlaySound() {
            if (clickSound != null && SoundService.Instance != null) {
                SoundService.Instance.PlaySound(clickSound, volume);
            }
        }
    }
}