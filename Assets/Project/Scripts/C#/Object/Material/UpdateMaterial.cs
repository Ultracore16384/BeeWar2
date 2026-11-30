using UnityEngine;
using UnityEngine.UI;

public class UpdateMaterial : MonoBehaviour
{
    [SerializeField] private Material material;

    private Vector2 _from;
    private float _maxRadius;

    private void Awake()
    {
        if (material == null)
        {
            if (TryGetComponent<SpriteRenderer>(out SpriteRenderer spriteRenderer)) material = spriteRenderer.material;
            else if (TryGetComponent<Image>(out Image image)) material = image.material;
        }
    }

    public void Init()
    {
        _from = new Vector2(Random.Range(0.3f, 0.6f), Random.Range(0.3f, 0.6f));
        _maxRadius = Mathf.Max(new float[] { _from.x, _from.x, 1f - _from.x, 1f - _from.y }) * 3f;
        material.SetVector("_From", _from);
    }

    public void UpdateMat(float time)
    {
        material.SetFloat("_Radius", _maxRadius * time);        
    }
}
