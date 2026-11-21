namespace Lmbds
{
    using UnityEngine;

    public static class Lambdas
    {
        public static int Sum(int[] intMassive)
        {
            int result = 0;
            for (int i = 0; i < intMassive.Length; i++) result += intMassive[i];
            return result;
        }
    }
}
