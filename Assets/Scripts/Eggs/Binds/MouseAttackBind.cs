using System;
using Eggs.Models;
using TinyMVC.Boot;
using TinyMVC.Boot.Binding;
using TinyReactive.Fields;

namespace Eggs.Binds {
    public class MouseAttackBind : Binder<AttackModel> {
        private AttackParameters _parameters;
        
        public MouseAttackBind() {
            ProjectContext.data.Get(out _parameters);
        }
        
        protected override void Bind(AttackModel model) {
            model.damage = new Observed<int>(_parameters.damage);
        }
    }
}