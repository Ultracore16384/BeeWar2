using UnityEngine;
using ScrMath;

public class RBPickable : MonoBehaviour
{
    private Rigidbody2D _mainRB;
    private Vector2 AddForceAt;

    private void Start()
    {
        if (!GetComponent<Rigidbody2D>() || !GetComponent<Collider2D>() || GetComponent<Collider2D>().isTrigger) Debug.LogError("RBPickable object haven`t all need extensions to work!");
        _mainRB = GetComponent<Rigidbody2D>();
    }

    private void OnMouseDown()
    {
        AddForceAt = ScreenMath.worldMousePos();
    }

    private void OnMouseDrag()
    {
        Vector2 worldMousePos = ScreenMath.worldMousePos();
        Vector2 pos = transform.position;
        if (Vector2.Distance(worldMousePos, pos) < 3f) _mainRB.AddForceAtPosition(Vector2.Normalize(worldMousePos - pos), AddForceAt);
    }
}
