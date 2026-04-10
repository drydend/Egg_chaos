using System;
using Boot;
using Sirenix.OdinInspector;
using TinyMVC.Dependencies;
using UnityEngine;

namespace Eggs {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class EggsParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public float defaultRespawnTime { get; private set; }
        
        [field: SerializeReference]
        public EggConfigBase[] configs { get; private set; }
        
        private const string _PATH = nameof(EggsParameters);
        
        public static EggsParameters LoadFromResources() => Resources.Load<EggsParameters>(_PATH);
    }
}