using Project.Libraries.TClamps;
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

[System.Serializable]
public struct Chain : IClampable
{
    public Tile tile;
    public Vector2Int shift;

    public Chain(Tile tile, Vector2Int shift)
    {
        this.tile = tile;
        this.shift = shift;
    }

    public bool Clamp()
    {
        return false;
    }
}

[System.Serializable]
public struct ItemMassive
{
    public Item[] massive;
}

[CreateAssetMenu(fileName = "MapBox", menuName = "ScriptableObjects/MapBox")]
public class MapBox : ScriptableObject, IClampable
{
    public Chain[] onMap;
    public Sprite icon;
    public float mass;
    public ItemMassive[] boxDown;
    public Item boxUp;
    public bool military;

    private void OnValidate()
    {
        if (Clamp()) Debug.LogWarning($"Экземпляр MapBox ({this.name}) был изменен с недопустимыми параметрами! Выполнено зажатие значений.");
    }

    public bool Clamp()
    {
        bool changed = false;
        changed |= TClamps.RecreateWithClampIfEmpty(ref onMap);
        changed |= TClamps.ClampFloatMin(ref mass, 0.01f);
        return changed;
    }
}
