using UnityEngine;

public static class Days
{
    private static Day[] days;

    public static Day get(int number)
    {
        return days[number];
    }

    public static void Init()
    {
        days = Resources.LoadAll<Day>("Days");

        MonoBehaviour.print($"{days.Length} days successfully loaded.");
    }
}
