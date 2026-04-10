using System.Collections.Generic;
using UnityEngine;

namespace Utilities {
    public static class TransformUtility {
        public static List<List<Transform>> GroupByDistance(Transform[] transforms, float groupDistance) {
            List<List<Transform>> groups = new List<List<Transform>>();
            
            if (transforms == null || transforms.Length == 0)
                return groups;
            
            Vector3 center = transforms[0].position;
            
            foreach (Transform t in transforms) {
                float distance = Vector3.Distance(center, t.position);
                
                int groupIndex = Mathf.FloorToInt(distance / groupDistance);
                
                while (groups.Count <= groupIndex)
                    groups.Add(new List<Transform>());
                
                groups[groupIndex].Add(t);
            }
            
            return groups;
        }
    }
}