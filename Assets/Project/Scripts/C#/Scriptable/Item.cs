using UnityEngine;

public enum ItemType
{
    Humanitary = 0,
    Build = 1,
    Military = 2,
    Other = 3
}

[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/Item")]
public class Item : ScriptableObject, IClampable
{
    public ItemType type;
    public Sprite icon;

    public bool Clamp()
    {
        return false;
    }
}
