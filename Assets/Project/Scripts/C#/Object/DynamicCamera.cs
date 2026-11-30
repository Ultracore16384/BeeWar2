using Project.Libraries.TClamps;
using System.Linq;
using UnityEngine;

public class DynamicCamera : MonoBehaviour, IClampable
{
    [SerializeField] private float zRotationMin;
    [SerializeField] private float zRotationMax;
    [SerializeField] private Vector2 MaxShift;
    [SerializeField] private float Dynamic;

    private float zRotationRange;
    private float xShift;
    private float yShift;
    private Vector3 startPos;

    private void Start()
    {
        zRotationRange = zRotationMax - zRotationMin;
        startPos = transform.position - (Vector3)(MaxShift * 0.5f);
        xShift = Random.Range(0, 10000f);
        yShift = xShift + Random.Range(0, 10000f);
    }

    private void Update()
    {
        float time = Time.time * Dynamic;
        transform.position = getPosition(time); 
        transform.rotation = getRotation(time);
    }

    private Vector3 getPosition(float time)
    {
        return new Vector3(Mathf.PerlinNoise1D(xShift + time) * MaxShift.x, Mathf.PerlinNoise1D(yShift + time) * MaxShift.y, 0f) + startPos;
    }

    private Quaternion getRotation(float time)
    {
        return Quaternion.Euler(0, 0, zRotationMin + (zRotationRange * Mathf.PerlinNoise1D(time)));
    }

    private void OnValidate()
    {
        if (Clamp()) Debug.LogError($"[DynamicCamera] ({name}) Have unacceptable input. Clamping.");
    }

    public bool Clamp()
    {
        bool[] Try = new bool[] {TClamps.CutFloat(ref zRotationMin, 360f), TClamps.CutFloat(ref zRotationMax, 360f) };
        return Try.Any(b => b);
    }
}
