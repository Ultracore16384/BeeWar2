using UnityEngine;

[System.Serializable]
public class CollisionSurface
{
    [SerializeField] static private float CamHorizontalViewAngle = 60f;

    [SerializeField] private float length = 1f;
    [SerializeField] private float angle = 30f;

    [SerializeField] private Vector2 _screenPos;
    [SerializeField] private Vector2 _screenSize;

    private Vector2 trygonometryKoefs;
    private Vector2 maxPoints;

    public void Init()
    {
        float radAngle = Mathf.Deg2Rad * angle;
        trygonometryKoefs = new Vector2(Mathf.Cos(radAngle), Mathf.Sin(radAngle));
        maxPoints = trygonometryKoefs * length;
    }

    public bool willFallOnTheTable(Vector3 from)
    {
        float k = from.x / trygonometryKoefs.x;
        return !(from.z < 0 || from.z > maxPoints.x || trygonometryKoefs.y * k > from.y);
    }

    public Vector3 fallOnPos(Vector3 from)
    {
        return new Vector3(from.x, trygonometryKoefs.y * from.x / trygonometryKoefs.x, from.z);
    }

    public static Vector3 getPixelSize(Vector3 pos)
    {
        return Vector3.zero;
    }
}
