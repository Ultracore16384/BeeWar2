using Project.Libraries.TClamps;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Project.Libraries.Lambdas;

[System.Serializable]
public struct Cargo : IClampable
{
    public int[] loadTypeCount;

    public bool Clamp()
    {
        bool changed = false;
        int enumElementCount = Enum.GetValues(typeof(ItemType)).Length;

        if (loadTypeCount == null || loadTypeCount.Length != enumElementCount)
        {
            loadTypeCount = new int[enumElementCount];
            loadTypeCount[0] = 1;
            return true;
        }

        for (int i = 0; i < loadTypeCount.Length; i++)
        {
            changed |= TClamps.ClampIntMin(ref loadTypeCount[i], 0);
        }

        if (loadTypeCount.Sum() == 0)
        {
            loadTypeCount[0] = 1;
            return true;
        }

        return changed;
    }
}

[System.Serializable]
public struct DayNews : IClampable
{
    public string news;
    public FlagRequirement requement;

    public bool Clamp()
    {
        return requement.Clamp();
    }
}

[CreateAssetMenu(fileName = "Day", menuName = "ScriptableObjects/Day")]
public class Day : ScriptableObject, IClampable
{
    private const string Plug = "PersonEvent";

    [SerializeField] private IRealizationSerializable[] dailyEventsInput;
    public LearnIteration[] dailyLearn;
    public Cargo[] cargos;
    public DayNews[] beginOfDayNews;
    public Item[] startItems;
    public MapBox[] boxesNeedInFirstCargo;
    public string[] possibleFlags;
    public float levelMaxTime;
    public float maxMistakesProcent;
    public float boxLetterDamagedProbability;

    private void OnValidate()
    {
        if (Clamp())
        {
            Debug.LogError($"Экземпляр Day ({this.name}) был изменен с недопустимыми параметрами! Выполнено зажатие значений.");
        }
    }
    
    public IGameEvent[] dailyEvents()
    { 
        Clamp();
        if (dailyEventsInput == null) return null;
        IGameEvent[] result = new IGameEvent[dailyEventsInput.Length];
        for (int i = 0; i < result.Length; i++) result[i] = (IGameEvent)dailyEventsInput[i].configured;
        return result;
    }

    public bool Clamp()
    {
        bool[] Try = new bool[] { TClamps.RecreateWithClampIfEmpty(ref cargos), TClamps.RecreateWithClampIfEmpty(ref beginOfDayNews), TClamps.ClampFloat(ref boxLetterDamagedProbability, 0f, 1f), TClamps.ClampFloatMin(ref levelMaxTime, 0f), TClamps.ClampFloat(ref maxMistakesProcent, 0f, 1f), false };
        if (dailyEventsInput != null)
        {
            List<IRealizationSerializable> temp = new List<IRealizationSerializable>();
            foreach (IRealizationSerializable Event in dailyEventsInput)
            {
                Type type = Type.GetType(Event.type);

                IRealizationSerializable toAdd = Event;
                if (type == null || !typeof(IGameEvent).IsAssignableFrom(type))
                {
                    toAdd.type = Plug;
                    toAdd.configured = Activator.CreateInstance(Type.GetType(Plug));
                }
                else
                {
                    if (Event.configured == null || Event.configured.GetType() != type) toAdd.configured = Activator.CreateInstance(type);
                }
                temp.Add(toAdd);
            }
            int oldLen = dailyEventsInput.Length;
            dailyEventsInput = temp.ToArray();
            Try[Try.Length - 1] = oldLen != dailyEventsInput.Length;
        }

        return Try.Any(b => b);
    }
}
