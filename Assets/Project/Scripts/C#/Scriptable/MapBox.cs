using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public struct Chain
{
    public Tile tile;
    public Vector2Int shift;

    public Chain(Tile tile, Vector2Int shift)
    {
        this.tile = tile;
        this.shift = shift;
    }
}

[System.Serializable]
public struct ItemMassive
{
    public Item[] massive;
}

[CreateAssetMenu(fileName = "MapBox", menuName = "ScriptableObjects/MapBox")]
public class MapBox : ScriptableObject
{
    public Chain[] onMap;
    public Sprite icon;
    public float mass;
    public ItemMassive[] boxDown;
    public Item boxUp;
    public bool haveDataList;
    public Vector2 dataListShiftPixels;
    public bool military;
}
