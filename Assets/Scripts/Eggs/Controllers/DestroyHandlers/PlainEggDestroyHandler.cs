using System;
using Economy;
using Eggs.Models;

namespace Eggs.Controllers.DestroyHandlers {
    public class PlainEggDestroyHandler : EggDestroyHandler {
        public PlainEggDestroyHandler(NestModel nest, EggModel egg, EconomyModel economy) : base(nest, egg, economy) { }
        
        protected override void OnDestroy() { }
    }
}