using UnityEngine;

public enum ItemType
{
    BoxPart = 0,
    Humanitary = 1,
    Build = 2,
    Military = 3
}

[CreateAssetMenu(fileName = "Item", menuName = "ScriptableObjects/Item")]
public class Item : ScriptableObject
{
    public ItemType type;
    public Sprite icon;
}
