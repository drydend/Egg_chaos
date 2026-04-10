using System;
using Eggs.Models;
using TinyMVC.Boot.Binding;
using TinyMVC.Dependencies;
using TinyReactive.Fields;

namespace Eggs.Binds {
    public class ActiveEggsBind : ObservedDependencyListBinder<EggModel> {
        protected override void Bind(ObservedDependencyList<EggModel> model) { }
    }
}