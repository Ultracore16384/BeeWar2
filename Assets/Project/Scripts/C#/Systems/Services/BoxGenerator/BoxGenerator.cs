using Project.Libraries.Random;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BoxData : ICloneable
{
    public string letter { get; private set; }
    public ItemType load { get; private set; }

    public BoxData(string letter, ItemType load)
    {
        this.letter = letter;
        this.load = load;
    }

    public object Clone()
    {
        return new BoxData(letter, load);
    }
}

public class Box : ICloneable
{
    public MapBox onMap { get; private set; }
    public BoxData data { get; private set; }

    public Box(MapBox mb, BoxData data)
    {
        this.onMap = mb;
        this.data = data;
    }

    public object Clone()
    {
        return new Box(onMap, (BoxData)data.Clone());
    }
}

[Serializable]
public class BoxGenerator : IBoxGeneratorService
{
    private readonly Dictionary<string, MapBox> BoxTypes = new Dictionary<string, MapBox>();
    private MapBox[] MilitaryBoxes;
    private MapBox[] CivilianBoxes;

    private IDaysService _daysService;

    public Box Generate(string type, string letter, ItemType load)
    {
        if (!BoxTypes.ContainsKey(type))
        {
            type = BoxTypes.Keys.First();
            Debug.LogError("There are no such box presented here.");
        }

        return new Box(BoxTypes[type], new BoxData(letter, load));
    }

    public Box Generate(string type, string letter)
    {
        return Generate(type, letter, BoxTypes[type].military ? ItemType.Military : (ItemType)UnityEngine.Random.Range(0, 2));
    }

    private string FromCity(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.Humanitary:
                return "г. Нижнеалтайск";
            case ItemType.Build:
                return "г. Лесогорово";
            case ItemType.Military:
                return "г. Железнорудный";
            case ItemType.Other:
                return "[СЕКРЕТНО]";
        }
        return "[СЕКРЕТНО]";
    }

    private string Purpose(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.Humanitary:
                return "Гуманит. груз";
            case ItemType.Build:
                return "Строит. мат.";
            case ItemType.Military:
                return "Воен. груз";
            case ItemType.Other:
                return "[СЕКРЕТНО]";
        }
        return "[СЕКРЕТНО]";
    }

    private string GenerateLetter(ItemType itemType)
    {
        return $"НОМЕР ГРУЗА - {UnityEngine.Random.Range(0, 100000)}\n" +
               $"ОТКУДА - {FromCity(itemType)}\n" +
               $"КУДА - г. Медвежатниково\n" +
               $"НАЗНАЧЕНИЕ - {Purpose(itemType)}\n";
    }

    public Box[] Generate(MapBox[] mapBoxes, ItemType loadedWith)
    {
        Box[] result = new Box[mapBoxes.Length];
        for (int i = 0; i < result.Length; i++) result[i] = new Box(mapBoxes[i], new BoxData((Project.Libraries.Random.Random.BoolStates(_daysService.dailyProb()) ? "" : GenerateLetter(loadedWith)), loadedWith));

        return result;
    }

    public Box[] Generate(ItemType withItem, int count)
    {
        Box[] result = new Box[count];
        MapBox[] massive = withItem == ItemType.Military? MilitaryBoxes : CivilianBoxes;
        for (int i = 0; i < count; i++) result[i] = new Box(massive[UnityEngine.Random.Range(0, massive.Length)], new BoxData((Project.Libraries.Random.Random.BoolStates(_daysService.dailyProb())? "" : GenerateLetter(withItem)), withItem));

        return result;
    }

    public int getBoxCount()
    {
        return BoxTypes.Keys.Count;
    }

    public string[] getKeys()
    {
        return BoxTypes.Keys.ToArray();
    }

    public void Init(object[] toInject)
    {
        _daysService = (IDaysService)toInject[0];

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

    public Type[] WhatINeed() => new Type[] { typeof(IDaysService) };
    public Type Realizes() => typeof(IBoxGeneratorService);
}
