namespace Project.Libraries.TClamps
{
    using System;
    using Unity.VisualScripting;
    using UnityEngine;

    public static class TClamps
    {
        /// <summary>
        /// It recreates the array so that it has a first element if it hasn’t been declared or is empty.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="array">Array</param>
        /// <returns>Was there a change?</returns>
        public static bool RecreateIfEmpty<T>(ref T[] array)
        {
            if (array == null || array.Length == 0)
            {
                array = new T[1];
                array[0] = default;
                return true;
            }
            return false;
        }

        /// <summary>
        /// It recreates the array so that it has a first clamped element if it hasn’t been declared or is empty.
        /// </summary>
        /// <typeparam name="T">Type</typeparam>
        /// <param name="array">Array</param>
        /// <returns>Was there a change?</returns>
        public static bool RecreateWithClampIfEmpty<T>(ref T[] array) where T : IClampable
        {
            T def = default;
            def.Clamp();
            if (array == null || array.Length == 0)
            {
                array = new T[1];
                array[0] = def;
                return true;
            }
            bool changed = false;
            for (int i = 0; i < array.Length; i++) changed |= array[i].Clamp();

            return changed;
        }

        /// <summary>
        /// Clamps some float so that it should be >, that min
        /// </summary>
        /// <param name="field">some float</param>
        /// <param name="min">minimal float</param>
        /// <returns>Was there a change?</returns>
        public static bool ClampFloatMin(ref float field, float min)
        {
            if (field > min) return false;
            field = Mathf.Max(field, min + 0.001f);
            return true;
        }

        /// <summary>
        /// Clamps some float so that it should be <, that max
        /// </summary>
        /// <param name="field">some float</param>
        /// <param name="max">max float</param>
        /// <returns>Was there a change?</returns>
        public static bool ClampFloatMax(ref float field, float max)
        {
            if (field < max) return false;
            field = Mathf.Min(field, max - 0.001f);
            return true;
        }

        /// <summary>
        /// Clamps some float so that should be >, than min and <, than max
        /// </summary>
        /// <param name="field">some float</param>
        /// <param name="min">minimal float</param>
        /// <param name="max">max float</param>
        /// <returns>Was there a change?</returns>
        public static bool ClampFloat(ref float field, float min, float max)
        {
            if (field > min && field < max) return false;
            field = Mathf.Clamp(field, min + 0.001f, max - 0.001f);
            return true;
        }

        /// <summary>
        /// Clamps some integer32 so that it should be >=, that min
        /// </summary>
        /// <param name="field">some integer32</param>
        /// <param name="min">minimal integer32</param>
        /// <returns>Was there a change?</returns>
        public static bool ClampIntMin(ref int field, int min)
        {
            if (field >= min) return false;
            field = Mathf.Max(field, min);
            return true;
        }

        /// <summary>
        /// Clamps some integer32 so that it should be <=, that max
        /// </summary>
        /// <param name="field">some integer32</param>
        /// <param name="max">max integer32</param>
        /// <returns>Was there a change?</returns>
        public static bool ClampIntMax(ref int field, int max)
        {
            if (field <= max) return false;
            field = Mathf.Min(field, max);
            return true;
        }

        /// <summary>
        /// Clamps some integer32 so that should be >=, than min and <=, than max
        /// </summary>
        /// <param name="field">some integer32</param>
        /// <param name="min">minimal integer32</param>
        /// <param name="max">max integer32</param>
        /// <returns>Was there a change?</returns>
        public static bool ClampInt(ref int field, int min, int max)
        {
            if (field >= min && field <= max) return false;
            field = Mathf.Clamp(field, min, max);
            return true;
        }

        /// <summary>
        /// Returns the first finded component in the scene, if referenced was null
        /// </summary>
        /// <param name="obj">reference</param>
        /// <returns>Was there a change?</returns>
        public static bool FindFirstComponentOfTypeIfNull<T>(ref T obj) where T : Component
        {
            if (obj != null) return false;
            obj = Component.FindFirstObjectByType<T>();
            return obj != null;
        }

        /// <summary>
        /// Clamps some float so that it = field % cutCycle
        /// </summary>
        /// <param name="field"></param>
        /// <param name="cutCycle"></param>
        /// <returns>Was there a change?</returns>
        public static bool CutFloat(ref float field, float cutCycle)
        {
            float result = field % cutCycle;
            bool changed = result != field;
            field = result;
            return changed;
        }
    }
}