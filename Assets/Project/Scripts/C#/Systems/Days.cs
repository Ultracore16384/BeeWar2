using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct FlagRequirement
{
    [SerializeField] private string[] flags;

    public bool IsMet()
    {
        foreach (var flag in flags) if (!Days.flag(flag)) return false;
        return true;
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

    public DayResults(int summaryBoxes, int rightDirectedBoxes, float maxTime, float beatInTime, string[] flagsTrueForDay)
    {
        this.summaryBoxes = summaryBoxes;
        this.rightDirectedBoxes = rightDirectedBoxes;
        this.maxTime = maxTime;
        this.beatInTime = beatInTime;
        this.flagsTrueForDay = flagsTrueForDay;
    }
}

public static class Days
{
    private static Day[] days;

    private static Dictionary<string, bool> loreFlags = new Dictionary<string, bool>();
    private static int currentDay;

    public static Cargo[] getCargos()
    {
        return days[currentDay].cargos;
    }

    public static string getNews()
    {
        for (int i = 0; i < days[currentDay].beginOfDayNews.Length; i++) if (days[currentDay].beginOfDayNews[i].requement.IsMet()) return days[currentDay].beginOfDayNews[i].news;
        return null;
    }
    
    public static bool flag(string id)
    {
        return loreFlags[id];
    }

    public static void Init()
    {
        days = Resources.LoadAll<Day>("Days");
        currentDay = 0;

        MonoBehaviour.print($"{days.Length} days successfully loaded.");
    }

    public static void AddDay(DayResults results)
    {
        foreach (string f in days[currentDay].possibleFlags) loreFlags.Add(f, false);
        foreach (string flag in results.flagsTrueForDay) loreFlags[flag] = true;
        currentDay++;
    }
}
