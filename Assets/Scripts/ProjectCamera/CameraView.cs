using TinyMVC.Dependencies;
using TinyMVC.Views;
using TinyMVC.Views.Generated;
using TinyUtilities;
using UnityEngine;

namespace Utilities {
    public class CameraView : View, IDependency, IApplyGeneratedContext {
        [field: SerializeField]
        public Camera camera;
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            camera = GetComponent<Camera>();
            base.Reset();
        }
    #endif
    }
}