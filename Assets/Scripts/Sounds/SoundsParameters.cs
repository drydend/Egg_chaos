using System;
using Sirenix.OdinInspector;
using TinyMVC.Dependencies;
using UnityEngine;

namespace Utilities {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class SoundsParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public Config mouseHitEgg;
        
        [field: SerializeField]
        public Config mouseHitGround;
        
        [field: SerializeField]
        public Config eggSpawn;
        
        [field: SerializeField]
        public Config fireEgg;
        
        [field: SerializeField]
        public Config meteorFly;
        
        [field: SerializeField]
        public Config meteorImpact;
        
        [Serializable]
        public sealed class Config {
            [field: SerializeField]
            public float volume { get; private set; } = 1f;
            
            [field: SerializeField]
            public AudioClip sound { get; private set; }
        }
        
        private const string _PATH = nameof(SoundsParameters);
        
        public static SoundsParameters LoadFromResources() => Resources.Load<SoundsParameters>(_PATH);
    }
}