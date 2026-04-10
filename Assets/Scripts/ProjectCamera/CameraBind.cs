using System;
using TinyMVC.Boot;
using TinyMVC.Boot.Binding;

namespace Utilities {
    public class CameraBind : Binder<CameraModel> {
        private CameraView _view;
        
        public CameraBind() {
            ProjectContext.data.Get(out _view);
        }
        
        protected override void Bind(CameraModel model) {
            model.camera = _view.camera;
        }
    }
}