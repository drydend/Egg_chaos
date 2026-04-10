using System.Collections.Generic;
using UnityEngine;

namespace ProjectExtensions {
    public static class RandomExtensions {
        public static float RandomRange(this System.Random random, float minValue, float maxValue) {
            return Mathf.Lerp(minValue, maxValue, (float)random.NextDouble());
        }
        
        public static Vector2 NextInsideUnitCircle(this System.Random random) {
            float angle = Mathf.Lerp(0, Mathf.PI * 2, (float)random.NextDouble());
            
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        }
        
        public static T GetRandom<T>(this List<T> source) => source[Random.Range(0, source.Count)];
        
        public static T GetRandom<T>(this List<T> source, System.Random random) => source[random.Next(0, source.Count)];
        
        public static T GetRandom<T>(this T[] source) => source[Random.Range(0, source.Length)];
        
        public static T[] Randomize<T>(this T[] source) {
            for (int itemId = 0; itemId < source.Length; itemId++) {
                int newId = Random.Range(0, source.Length);
                source.Swap(itemId, newId);
            }
            
            return source;
        }
        
        public static void Swap<T>(this T[] source, int index1, int index2) {
            (source[index1], source[index2]) = (source[index2], source[index1]);
        }
        
        public static T GetRandom<T>(this T[] source, System.Random random) => source[random.Next(0, source.Length)];
        
        public static T[] GetRandomAllUnique<T>(this T[] source, int count, System.Random random) {
            if (count > source.Length) {
                count = source.Length;
            }
            
            T[] elements = new T[count];
            
            List<T> list = new List<T>(source.Length);
            
            for (int i = 0; i < source.Length; i++) {
                list.Add(source[i]);
            }
            
            for (int i = 0; i < count; i++) {
                int randIndex = random.Next(0, list.Count - 1);
                elements[i] = list[randIndex];
                list.RemoveAt(randIndex);
            }
            
            return elements;
        }
        
        public static T[] GetRandomAllUnique<T>(this T[] source, int count) {
            if (count > source.Length) {
                count = source.Length;
            }
            
            T[] elements = new T[count];
            
            List<T> list = new List<T>(source.Length);
            
            for (int i = 0; i < source.Length; i++) {
                list.Add(source[i]);
            }
            
            for (int i = 0; i < count; i++) {
                int randIndex = Random.Range(0, list.Count);
                elements[i] = list[randIndex];
                list.RemoveAt(randIndex);
            }
            
            return elements;
        }
        
        public static List<T> GetRandomAllUnique<T>(this List<T> source, int count, out List<T> leftItems) {
            if (count > source.Count) {
                count = source.Count;
            }
            
            List<T> elements = new List<T>(count);
            
            List<T> list = new List<T>(source.Count);
            
            for (int i = 0; i < source.Count; i++) {
                list.Add(source[i]);
            }
            
            for (int i = 0; i < count; i++) {
                int randIndex = Random.Range(0, list.Count);
                elements.Add(list[randIndex]);
                list.RemoveAt(randIndex);
            }
            
            leftItems = list;
            
            return elements;
        }
        
        public static List<T> GetRandomAllUnique<T>(this List<T> source, int count) {
            if (count > source.Count) {
                count = source.Count;
            }
            
            List<T> elements = new List<T>(count);
            
            List<T> list = new List<T>(source.Count);
            
            for (int i = 0; i < source.Count; i++) {
                list.Add(source[i]);
            }
            
            for (int i = 0; i < count; i++) {
                int randIndex = Random.Range(0, list.Count);
                elements.Add(list[randIndex]);
                list.RemoveAt(randIndex);
            }
            
            return elements;
        }
        
        public static List<T> GetRandomAllUnique<T>(this List<T> source, int count, System.Random random) {
            if (count > source.Count) {
                count = source.Count;
            }
            
            List<T> elements = new List<T>(count);
            
            List<T> list = new List<T>(source.Count);
            
            for (int i = 0; i < source.Count; i++) {
                list.Add(source[i]);
            }
            
            for (int i = 0; i < count; i++) {
                int randIndex = random.Next(0, list.Count);
                elements.Add(list[randIndex]);
                list.RemoveAt(randIndex);
            }
            
            return elements;
        }
        
        public static T[] GetRandomAllUnique<T>(this T[] source, System.Random random, int count) {
            if (count > source.Length) {
                count = source.Length;
            }
            
            T[] selectedElements = new T[count];
            
            List<T> list = new List<T>(source.Length);
            
            for (int i = 0; i < source.Length; i++) {
                list.Add(source[i]);
            }
            
            for (int i = 0; i < count; i++) {
                int randIndex = random.Next(0, list.Count);
                selectedElements[i] = list[randIndex];
                list.RemoveAt(randIndex);
            }
            
            return selectedElements;
        }
    }
}