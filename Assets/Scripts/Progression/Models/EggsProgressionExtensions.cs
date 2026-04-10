using Eggs;

namespace Progression {
    public static class EggsProgressionExtensions {
        public static EggProgressionModel GetEggProgression(this EggsProgressionModel model, EggType type) {
            for (int i = 0; i < model.eggs.Length; i++) {
                if (model.eggs[i].config.type == type) {
                    return model.eggs[i];
                }
            }
            
            return null;
        }
    }
}