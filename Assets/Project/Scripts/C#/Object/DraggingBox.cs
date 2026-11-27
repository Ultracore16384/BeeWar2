using System.Threading;
using UnityEngine;

public class DraggingBox : MonoBehaviour, IDragBox
{
    private Box _box;
    private CancellationTokenSource _wasTaken;

    private BoxCollider2D _collider;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;

    private bool _takeable = false;

    private void OnEnable()
    {
        _collider = GetComponent<BoxCollider2D>();
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Init(Box box, CancellationTokenSource wasTaken)
    {
        _box = box;
        _wasTaken = wasTaken;
        Sprite sprite = Services.instancesSerivce.Default(box.onMap.icon);
        Rect spriteRect = sprite.rect;
        _collider.size = new Vector2(1, spriteRect.height / (float)spriteRect.width) * (spriteRect.width / (float)sprite.pixelsPerUnit);
        _collider.offset = _collider.size / 2f;
        _rb.mass = box.onMap.mass;
        _spriteRenderer.sprite = sprite;

        _takeable = true;
    }

    public void AddForce(Vector2 force)
    {
        _rb.AddForce(force);
    }

    public bool TryTake(out Box box)
    {
        box = null;
        if (!_takeable) return false;

        box = (Box)_box.Clone();
        _wasTaken.Cancel();
        Destroy(gameObject);
        return true;
    }

    public void Destroy() => Destroy(gameObject);

    public Vector2 GetPosition() => transform.position;

    public void SetPosition(Vector2 position) => transform.position = position;

    public void SetScale(Vector3 newScale) => transform.localScale = newScale;
}
