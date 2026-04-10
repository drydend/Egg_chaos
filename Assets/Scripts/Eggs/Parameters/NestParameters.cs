using Boot;
using TinyMVC.Dependencies;
using UnityEngine;

namespace Eggs {
    [CreateAssetMenu(menuName = "Parameters/" + _PATH, fileName = _PATH)]
    public class NestParameters : ScriptableObject, IDependency {
        [field: SerializeField]
        public NestView nest { get; private set; }
        
        private const string _PATH = nameof(NestParameters);
        
        public static NestParameters LoadFromResources() => Resources.Load<NestParameters>(_PATH);
    }
}

