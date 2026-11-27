namespace Project.Libraries.ScreenMath
{
    using UnityEngine;

    public static class ScreenMath
    {
        public static Vector2 mouseCanvasPosF()
        {
            return Input.mousePosition;
        }

        public static Vector2Int mouseCanvasPosI()
        {
            return Vector2Int.FloorToInt(mouseCanvasPosF());
        }

        public static Vector2 worldMousePos()
        {
            return Camera.main.ScreenToWorldPoint(Input.mousePosition);
        }

        public static Vector2 worldToCanvas(Vector2 world)
        {
            return Camera.main.WorldToScreenPoint(world);
        }

        public static Vector2 canvasToWorld(Vector2 canvas)
        {
            return Camera.main.ScreenToWorldPoint(canvas);
        }

        public static Vector2 posInCanvas(GameObject obj)
        {
            return worldToCanvas(obj.transform.position);
        }
    }
}
