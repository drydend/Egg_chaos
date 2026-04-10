using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour {
    [SerializeField] private AudioClip[] tracks;
    
    private AudioSource audioSource;
    private int currentIndex;
    
    private void Awake() {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = false;
    }
    
    private void Start() {
        if (tracks == null || tracks.Length == 0) {
            Debug.LogWarning("Playlist is empty");
            return;
        }
        
        StartCoroutine(PlayPlaylist());
    }
    
    private IEnumerator PlayPlaylist() {
        while (true) {
            audioSource.clip = tracks[currentIndex];
            audioSource.Play();
            
            yield return new WaitForSeconds(audioSource.clip.length);
            
            currentIndex = (currentIndex + 1) % tracks.Length;
        }
    }
}