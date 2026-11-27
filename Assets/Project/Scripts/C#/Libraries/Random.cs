namespace Project.Libraries.Random
{
    using UnityEngine;

    public static class Random
    {
        public static bool BoolStates(float trueProbability)
        {
            return UnityEngine.Random.Range(0, (int)(1 / trueProbability) + 1) == 0;
        }
    }
}