using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "Ending", menuName = "ScriptableObjects/Ending")]
public class Ending : ScriptableObject, IClampable
{
    public FlagsRequirement Requirement;
    public string text;
    public Sprite sprite;

    private void OnValidate()
    {
        if (Clamp()) Debug.LogError("");
    }

    public bool Clamp()
    {
        bool[] Try = new bool[] { Requirement.Clamp() };
        return Try.Any(b => b);
    }
}
