using UnityEngine;

public class DraggingBox : MonoBehaviour
{
    private Box _box;

    private BoxCollider2D _collider;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;

    private void OnEnable()
    {
        _collider = GetComponent<BoxCollider2D>();
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(Box box)
    {
        _box = box;
        Rect spriteRect = box.onMap.icon.rect;
        _collider.size = new Vector2(1, spriteRect.height / (float)spriteRect.width) * (spriteRect.width / (float)box.onMap.icon.pixelsPerUnit);
        _collider.offset = _collider.size / 2f;
        _rb.mass = box.onMap.mass;
        _spriteRenderer.sprite = box.onMap.icon;
    }

    public void AddForce(Vector2 force)
    {
        _rb.AddForce(force);
    }

    public Box Destroy()
    {
        Destroy(gameObject);
        return _box;
    }
}
