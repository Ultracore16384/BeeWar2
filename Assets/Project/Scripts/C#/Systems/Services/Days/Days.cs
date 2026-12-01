using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public struct FlagRequirement
{
    [SerializeField] private string flag;
    [SerializeField] private bool state;

    public bool IsMet() => Services.daysService.flag(flag) == state;
}

[System.Serializable]
public struct FlagsRequirement : IClampable
{
    [SerializeField] private FlagRequirement[] flags;

    public int FlagCount()
    {
        return flags.Length;
    }

    public bool IsMet()
    {
        foreach (var flag in flags) if (!flag.IsMet()) return false;
        return true;
    }

    public bool Clamp()
    {
        return false;
    }
}

public struct LoreFlag
{
    public string id { get; private set; }
    public bool state { get; private set; }

    public LoreFlag(string id, bool state)
    {
        this.id = id;
        this.state = state;
    }
}

public class DayResults
{
    public int summaryBoxes { get; private set; }
    public int rightDirectedBoxes { get; private set; }
    public float maxTime { get; private set; }
    public float beatInTime { get; private set; }
    public string[] flagsTrueForDay { get; private set; }

    public float accuracy() => rightDirectedBoxes / (float)Mathf.Max(summaryBoxes, 1);

    public DayResults(int summaryBoxes, int rightDirectedBoxes, float maxTime, float beatInTime, string[] flagsTrueForDay)
    {
        this.summaryBoxes = summaryBoxes;
        this.rightDirectedBoxes = rightDirectedBoxes;
        this.maxTime = maxTime;
        this.beatInTime = beatInTime;
        this.flagsTrueForDay = flagsTrueForDay;
    }
}

[Serializable]
public class Days : IDaysService
{ 
    private Day[] days;

    private Dictionary<string, bool> loreFlags = new Dictionary<string, bool>();
    private int currentDay;

    public Cargo[] getCargos()
    {
        return days[currentDay].cargos;
    }

    public string getNews()
    {
        for (int i = 0; i < days[currentDay].beginOfDayNews.Length; i++) if (days[currentDay].beginOfDayNews[i].requement.IsMet()) return days[currentDay].beginOfDayNews[i].news;
        return null;
    }
    
    public bool flag(string id)
    {
        if (!loreFlags.ContainsKey(id)) return false;
        return loreFlags[id];
    }

    public LearnIteration[] getTodayLearn()
    {
        return days[currentDay].dailyLearn;
    }

    public IGameEvent[] getTodayEvents()
    {
        return days[currentDay].dailyEvents();
    }

    public MapBox[] anySituationFirstCargoLoadedWith() => days[currentDay].boxesNeedInFirstCargo;
    public Item[] startItems() => days[currentDay].startItems;
    public bool IsLastDay() => currentDay >= days.Length - 1;
    public float minAccuracy() => days[currentDay].minAccuracy;
    public float dailyProb() => days[currentDay].boxLetterDamagedProbability;

    public float dayMaxTime() => days[currentDay].levelMaxTime;

    public void Clear()
    {
        loreFlags.Clear();
        currentDay = 0;
    }

    public void Init(object[] toInject)
    {
        days = Resources.LoadAll<Day>("Days");
        currentDay = 0;

        MonoBehaviour.print($"{days.Length} days successfully loaded.");
    }

    public void AddDay(DayResults results)
    {
        if (results == null) return;
        foreach (string f in days[currentDay].possibleFlags) AddFlag(f, false);
        foreach (string flag in results.flagsTrueForDay) AddFlag(flag, true);
        currentDay++;
    }

    public void AddFlag(string flag, bool state)
    {
        if (!loreFlags.ContainsKey(flag)) loreFlags.Add(flag, state);
        else loreFlags[flag] = state;
    }

    public Type[] WhatINeed() => new Type[] { };
    public Type Realizes() => typeof(IDaysService);
}
