using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class EndingService : IEndingService, IClampable
{
    [SerializeField] private Ending Default;
    [SerializeField] private string ResourcesToEndings;

    private Dictionary<string, Ending> Endings = new Dictionary<string, Ending>();
    private Ending[] Sorted;
    private IDaysService _days;
    private Ending persistent;

    public Ending getEnding()
    {
        if (persistent != null) return persistent;

        for (int i = 0; i < Sorted.Length; i++)
        {
            Debug.Log($"[EndingService] {i} {Sorted[i].name}.");
            if (Sorted[i].Requirement.IsMet()) return Sorted[i];
        }
        return Default;
    }

    public void setPersistentEnding(string name)
    {
        if (!Endings.ContainsKey(name)) return;

        persistent = Endings[name];
    }

    public void Init(object[] toInject)
    {
        Clamp();
        persistent = null;
        _days = (IDaysService)toInject[0];
        Ending[] load = Resources.LoadAll<Ending>(ResourcesToEndings);
        Sorted = load.OrderByDescending(e => e.Requirement.FlagCount()).ToArray();
        foreach (Ending e in load) Endings.Add(e.name, e);
        Debug.Log($"[EndingService] Loaded {Sorted.Length} endings.");
    }

    public bool Clamp()
    {
        return false;
    }

    public Type Realizes() => typeof(IEndingService);
    public Type[] WhatINeed() => new Type[] { typeof(IDaysService) };
}
