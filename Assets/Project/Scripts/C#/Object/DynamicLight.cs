using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DynamicLight : MonoBehaviour
{
    [SerializeField] private float _dynamicK;
    [SerializeField] private float _intensityMin;
    [SerializeField] private float _intensityMax;

    private float _intensityDeltaMax;
    private float _shift;

    private Light2D _mainLight;

    private void Awake()
    {
        _mainLight = GetComponent<Light2D>();
        _intensityDeltaMax = _intensityMax - _intensityMin;
        _shift = UnityEngine.Random.Range(0f, 10000f);
    }

    private void Update()
    {
        _mainLight.intensity = _intensityMin + (Mathf.PerlinNoise1D(_shift + (Time.time * _dynamicK)) * _intensityDeltaMax);
    }
}
