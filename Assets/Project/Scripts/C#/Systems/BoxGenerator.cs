using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class BoxGenerator
{
    private static readonly Dictionary<string, MapBox> BoxTypes = new Dictionary<string, MapBox>();

    public static Box Generate(string type, string letter)
    {
        return new Box(BoxTypes[type], new BoxData(letter, BoxTypes[type].military ? ItemType.Military : (ItemType)Random.Range(1, 3)));
    }

    public static int getBoxCount()
    {
        return BoxTypes.Keys.Count;
    }

    public static string[] getKeys()
    {
        return BoxTypes.Keys.ToArray();
    }

    public static void Init()
    {
        foreach (MapBox MBData in Resources.LoadAll<MapBox>("Boxes")) BoxTypes.Add(MBData.name, MBData);
        MonoBehaviour.print($"BoxGenerator successfully loaded with {getBoxCount()} box types.");
    }
}
