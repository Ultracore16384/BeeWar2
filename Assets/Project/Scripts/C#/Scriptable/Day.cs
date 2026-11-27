using Project.Libraries.TClamps;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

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
            for (int i = 0; i < enumElementCount; i++) loadTypeCount[i] = 0;
            return true;
        }
        for (int i = 0; i < loadTypeCount.Length; i++) changed |= TClamps.ClampIntMin(ref loadTypeCount[i], 0);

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
    public string[] possibleFlags;
    public float boxLetterDamagedProbability;

    private void OnValidate()
    {
        if (Clamp())
        {
            EditorUtility.SetDirty(this);
            Debug.LogWarning($"Экземпляр Day ({this.name}) был изменен с недопустимыми параметрами! Выполнено зажатие значений.");
        }
    }
    
    public IGameEvent[] dailyEvents()
    {
        Clamp();
        IGameEvent[] result = new IGameEvent[dailyEventsInput.Length];
        for (int i = 0; i < result.Length; i++) result[i] = (IGameEvent)dailyEventsInput[i].configured;
        return result;
    }

    public bool Clamp()
    {
        bool[] Try = new bool[] { TClamps.RecreateWithClampIfEmpty(ref cargos), TClamps.RecreateWithClampIfEmpty(ref beginOfDayNews), TClamps.RecreateWithClampIfEmpty(ref dailyLearn), TClamps.ClampFloat(ref boxLetterDamagedProbability, 0f, 1f) };
        List<IRealizationSerializable> temp = new List<IRealizationSerializable>();
        foreach (IRealizationSerializable service in dailyEventsInput)
        {
            Type type = Type.GetType(service.type);

            IRealizationSerializable toAdd = service;
            if (type == null || !typeof(IGameEvent).IsAssignableFrom(type))
            {
                toAdd.type = Plug;
                toAdd.configured = Activator.CreateInstance(Type.GetType(Plug));
            }
            else
            {
                if (service.configured == null || service.configured.GetType() != type) toAdd.configured = Activator.CreateInstance(type);
            }
            temp.Add(toAdd);
        }
        int oldLen = dailyEventsInput.Length;
        dailyEventsInput = temp.ToArray();

        return Try.Any(b => b) || oldLen != dailyEventsInput.Length;
    }
}
