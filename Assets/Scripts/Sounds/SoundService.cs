using UnityEngine;

namespace Utilities {
    public class SoundService : MonoBehaviour {
        public static SoundService Instance { get; private set; }
        
        [SerializeField] private AudioSource audioSource;
        
        private void Awake() {
            if (Instance != null && Instance != this) {
                Destroy(gameObject);
                return;
            }
            
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
        }
        
        public void PlaySound(SoundsParameters.Config config) => PlaySound(config.sound, config.volume);
        
        public void PlaySound(AudioClip clip, float volume = 1f) {
            if (clip == null)
                return;
            
            audioSource.PlayOneShot(clip, volume);
        }
    }
}