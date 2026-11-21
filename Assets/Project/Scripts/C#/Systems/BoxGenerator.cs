using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class BoxGenerator
{
    private static readonly Dictionary<string, MapBox> BoxTypes = new Dictionary<string, MapBox>();
    private static MapBox[] MilitaryBoxes;
    private static MapBox[] CivilianBoxes;

    public static Box Generate(string type, string letter, ItemType load)
    {
        return new Box(BoxTypes[type], new BoxData(letter, load));
    }

    public static Box Generate(string type, string letter)
    {
        return Generate(type, letter, BoxTypes[type].military ? ItemType.Military : (ItemType)Random.Range(0, 2));
    }

    public static Box[] Generate(ItemType withItem, int count)
    {
        Box[] result = new Box[count];
        MapBox[] massive = withItem == ItemType.Military? MilitaryBoxes : CivilianBoxes;
        for (int i = 0; i < count; i++) result[i] = new Box(massive[Random.Range(0, massive.Length)], new BoxData("", withItem));

        return result;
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
        List<MapBox> military = new List<MapBox>();
        List<MapBox> civilian = new List<MapBox>();
        foreach (MapBox MBData in Resources.LoadAll<MapBox>("Boxes"))
        {
            BoxTypes.Add(MBData.name, MBData);
            if (MBData.military) military.Add(MBData);
            else civilian.Add(MBData);
        }
        MilitaryBoxes = military.ToArray();
        CivilianBoxes = civilian.ToArray();

        MonoBehaviour.print($"BoxGenerator successfully loaded with {getBoxCount()} box types.");
    }
}
