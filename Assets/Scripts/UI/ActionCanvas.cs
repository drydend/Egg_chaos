using TinyMVC.Loop;
using TinyMVC.Views;
using TinyMVC.Views.Generated;

namespace UI {
    public class ActionCanvas : View, IBeginPlay, IApplyGeneratedContext {
        public View[] components;
        
        public void BeginPlay() {
            this.Connect(components);
        }
    }
}