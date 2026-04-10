using System.Collections.Generic;
using TinyMVC.Dependencies;
using UnityEngine;

namespace Eggs.Models {
    public static class NestModelExtensions {
        public static bool TryGetNextInactive(this DependencyPool<NestModel> nests, out NestModel nest) {
            for (int i = 0; i < nests.length; i++) {
                if (nests[i].state.value == NestModel.State.Inactive) {
                    nest = nests[i];
                    return true;
                }
            }
            
            nest = null;
            return false;
        }
        
        public static List<EggModel> GetEggsInScaledRadius(this DependencyPool<NestModel> objects, Vector3 center, float radius) {
            List<EggModel> result = new List<EggModel>();
            
            foreach (NestModel nest in objects) {
                Vector3 delta = nest.view.transform.position - center;
                
                // учитываем искажение
                float scaledX = delta.x / 2f;
                float scaledY = delta.y / 0.9f;
                
                float distance = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);
                
                if (distance <= radius) {
                    if (nest.egg.value != null) {
                        result.Add(nest.egg.value);
                    }
                }
            }
            
            return result;
        }
        
        public static List<NestModel> GetNestsWithEggsInScaledRadius(this DependencyPool<NestModel> objects, Vector3 center, float radius) {
            List<NestModel> result = new List<NestModel>();
            
            foreach (NestModel nest in objects) {
                Vector3 delta = nest.view.transform.position - center;
                
                // учитываем искажение
                float scaledX = delta.x / 2f;
                float scaledY = delta.y / 0.9f;
                
                float distance = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);
                
                if (distance <= radius) {
                    if (nest.egg.value == null) {
                        continue;
                    }
                    
                    result.Add(nest);
                }
            }
            
            return result;
        }
        
        
        public static List<NestModel> GetEmptyNestsInScaledRadius(this DependencyPool<NestModel> objects, Vector3 center, float radius) {
            List<NestModel> result = new List<NestModel>();
            
            foreach (NestModel nest in objects) {
                Vector3 delta = nest.view.transform.position - center;
                
                // учитываем искажение
                float scaledX = delta.x / 2f;
                float scaledY = delta.y / 0.9f;
                
                float distance = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);
                
                if (distance <= radius) {
                    if (nest.egg.value != null) {
                        continue;
                    }
                    
                    result.Add(nest);
                }
            }
            
            return result;
        }
        
        public static List<NestModel> GetNestsInScaledRadius(this DependencyPool<NestModel> objects, Vector3 center, float radius) {
            List<NestModel> result = new List<NestModel>();
            
            foreach (NestModel obj in objects) {
                Vector3 delta = obj.view.transform.position - center;
                
                // учитываем искажение
                float scaledX = delta.x / 2f;
                float scaledY = delta.y / 0.9f;
                
                float distance = Mathf.Sqrt(scaledX * scaledX + scaledY * scaledY);
                
                if (distance <= radius) {
                    result.Add(obj);
                }
            }
            
            return result;
        }
    }
}