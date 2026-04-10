using Eggs.Models;
using TinyMVC.Boot;
using TinyMVC.Dependencies;
using TinyMVC.Views;
using TinyMVC.Views.Generated;
using TinyReactive;
using TinyUtilities;
using UnityEngine;

namespace Eggs {
    public class NestViewPool : ViewPoolGlobal<NestView>, IApplyResolving, IUnload, IDependency, IApplyGeneratedContext {
        public NestView centerNest;
        
        public void ApplyResolving() {
            ProjectContext.data.Get(out DependencyPool<NestModel> models);
            
            for (int i = 0; i < views.Length; i++) {
                views[i].Construct(models[i]);
            }
        }
        
        public void Unload() {
            for (int i = 0; i < views.Length; i++) {
                views[i].Unload();
            }
        }
        
    #if UNITY_EDITOR
        [ContextMenu(InspectorNames.SOFT_RESET)]
        public override void Reset() {
            base.Reset();
            
            if (views.Length > 1) {
                SortByDistanceFromCenter(views);
            }
        }
        
        private void SortByDistanceFromCenter<T>(T[] transforms) where T : View {
            if (transforms == null || transforms.Length <= 1)
                return;
            
            Vector3 center = centerNest.transform.position;
            
            const float scaleX = 2f;
            const float scaleY = 0.9f;
            
            for (int i = 0; i < transforms.Length - 1; i++) {
                for (int j = i; j < transforms.Length; j++) {
                    float distI = GetScaledSqrDistance(transforms[i].transform.position, center, scaleX, scaleY);
                    float distJ = GetScaledSqrDistance(transforms[j].transform.position, center, scaleX, scaleY);
                    
                    if (distJ < distI) {
                        (transforms[i], transforms[j]) = (transforms[j], transforms[i]);
                    }
                }
            }
        }
        
        private float GetScaledSqrDistance(Vector3 pos, Vector3 center, float scaleX, float scaleY) {
            Vector3 delta = pos - center;
            
            float x = delta.x / scaleX;
            float y = delta.y / scaleY;
            
            return x * x + y * y;
        }
    #endif
    }
}