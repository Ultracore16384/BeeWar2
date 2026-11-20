namespace CustCalculations
{
    using UnityEngine;
    using UnityEngine.UIElements;

    public static class CustomCalculations
    {
        public static Vector2 needSizeWithSprite(Sprite sprite)
        {
            Rect spriteRect = sprite.rect;
            int width = (int)spriteRect.width;
            int height = (int)spriteRect.height;
            return width > height ? new Vector2(width / (float)height, 1) : new Vector2(1, width / (float)height);
        }
    }
}
