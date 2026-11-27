namespace Project.Libraries.VisualTasks
{
    using Cysharp.Threading.Tasks;
    using System;
    using System.Threading;
    using UnityEngine;

    public static class VisualTasks
    {
        public static float Lerp(float k)
        {
            return k;
        }

        public static float SLerp(float k)
        {
            return k * k;
        }

        public static float SILerp(float k)
        {
            float k3 = k * k * k;
            float k4 = k3 * k;
            float k5 = k4 * k;
            return (10 * k3) - (15 * k4) + (6 * k5);
        }

        public static async UniTask LerpFloat(Func<float, float> f, Action<float> setValue, float start, float end, float inSeconds, CancellationToken ct)
        { 
            float endItIn = Time.time + inSeconds;
            float k1 = end - start;

            while (Time.time < endItIn)
            {
                float k2 = f(1 - ((endItIn - Time.time) / inSeconds));
                setValue(k1 * k2 + start);
                await UniTask.Yield(ct);
            }

            setValue(end);
        }

        public static async UniTask LerpAlpha(Func<float, float> f, Action<float> setValue, bool zeroToOne, float inSeconds, CancellationToken ct)
        {
            float from = zeroToOne ? 0 : 1;
            await LerpFloat(f, setValue, from, 1 - from, inSeconds, ct);
        }

        public static async UniTask LerpColorAlpha(Func<float, float> f, Action<Color> setValue, Color color, float start, float end, float inSeconds, CancellationToken ct)
        {
            float endItIn = Time.time + inSeconds;
            float k1 = end - start;

            while (Time.time < endItIn)
            {
                float k2 = f(1 - ((endItIn - Time.time) / inSeconds));
                setValue(new Color(color.r, color.g, color.b, k1 * k2 + start));
                await UniTask.Yield(ct);
            }

            setValue(new Color(color.r, color.g, color.b, end));
        }

        public static async UniTask LerpAllOfVector3ToWithZ(Action<Vector3> setSize, float z, float from, float to, float inSeconds, CancellationToken ct)
        {
            float endItIn = Time.time + inSeconds;
            float k1 = to - from;

            while (Time.time < endItIn)
            {
                float k2 = 1 - ((endItIn - Time.time) / inSeconds);
                float size = k1 * k2 + from;
                setSize(new Vector3(size, size, z));
                await UniTask.Yield(ct);
            }

            setSize(new Vector3(to, to, z));
        }

        public static async UniTask LerpVector2ToVector2WithZ(Func<float, float> f, Action<Vector3> setPos, Vector2 from, Vector2 to, float z, float inSeconds, CancellationToken ct)
        {
            float endItIn = Time.time + inSeconds;
            Vector2 k1 = to - from;

            while (Time.time < endItIn)
            {
                float k2 = f(1 - ((endItIn - Time.time) / inSeconds));
                Vector3 pos = k1 * k2 + from;
                pos.z = z;
                setPos(pos);
                await UniTask.Yield(ct);
            }

            setPos(new Vector3(to.x, to.y, z));
        }

        public static async UniTask LerpQuaternion(Func<float, float> f, Action<Quaternion> setQ, Quaternion from, Quaternion to, float inSeconds, CancellationToken ct)
        {
            float endItIn = Time.time + inSeconds;
            Vector3 k1 = to.eulerAngles - from.eulerAngles;

            while (Time.time < endItIn)
            {
                float k2 = f(1 - ((endItIn - Time.time) / inSeconds));
                Vector3 euler = k1 * k2 + from.eulerAngles;
                setQ(Quaternion.Euler(euler));
                await UniTask.Yield(ct);
            }

            setQ(to);
        }

        public static async UniTask LerpString(Func<float, float> f, Action<string> setS, string from, string additive, float inSeconds, CancellationToken ct)
        {
            float endItIn = Time.time + inSeconds;
            float k1 = additive.Length;

            while (Time.time < endItIn)
            {
                float k2 = f(1 - ((endItIn - Time.time) / inSeconds));
                string text = from + additive.Substring(0, (int)(k1 * k2));
                setS(text);
                await UniTask.Yield(ct);
            }

            setS(from + additive);
        }
    }
}
