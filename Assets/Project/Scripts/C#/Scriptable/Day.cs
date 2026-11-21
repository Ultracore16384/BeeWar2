using UnityEngine;

[System.Serializable]
public struct Cargo
{
    public int[] loadTypeCount;
}

[CreateAssetMenu(fileName = "Day", menuName = "ScriptableObjects/Day")]
public class Day : ScriptableObject
{
    public Cargo[] cargos;
    public string beginOfDayNews;
}
