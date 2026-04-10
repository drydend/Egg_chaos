using System;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;

namespace Economy {
    public class EconomyBind : Binder<EconomyModel> {
        protected override void Bind(EconomyModel model) {
            model.gold = new Observed<int>();
        }
    }
}