namespace Project.Libraries.CustomCalculations
{
    using UnityEngine;

    public static class CustomCalculations
    {
        public static Vector2 needSizeWithSprite(Sprite sprite)
        {
            Rect spriteRect = sprite.rect;
            int width = (int)spriteRect.width;
            int height = (int)spriteRect.height;
            return width > height ? new Vector2(width / (float)height, 1) : new Vector2(1, width / (float)height);
        }

        public static int getOffsetIndex(Vector2 vector, Vector2 offset, int returnIfCannot = -1)
        {
            if (offset.x == 0 && offset.y == 0) return returnIfCannot;

            if (offset.x == 0 || offset.y == 0) return (int)(Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.y)) == Mathf.Abs(offset.x) ? vector.x / offset.x : vector.y / offset.y);
            else
            {
                Vector2Int divided = Vector2Int.FloorToInt(vector / offset);
                return divided.x == divided.y ? divided.x : returnIfCannot;
            }
        }

        public static int getRotateSpriteIndexByPosDelta(Vector2 from, Vector2 to)
        {
            Vector2 delta = to - from;
            float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
            return Mathf.RoundToInt(angle / 90f);
        }
    }
}
