using UnityEngine;

[System.Serializable]
public struct Cargo
{
    public int[] loadTypeCount;
}

[System.Serializable]
public struct DayNews
{
    public string news;
    public FlagRequirement requement;
}

[CreateAssetMenu(fileName = "Day", menuName = "ScriptableObjects/Day")]
public class Day : ScriptableObject
{
    public Cargo[] cargos;
    public DayNews[] beginOfDayNews;
    public string[] possibleFlags;
}
