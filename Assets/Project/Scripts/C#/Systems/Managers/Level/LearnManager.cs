using Cysharp.Threading.Tasks;
using Project.Libraries.TClamps;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;

[Serializable]
public struct LearnIteration : IClampable
{
    public string[] text;
    public string needsFlag;

    public bool Clamp()
    {
        bool changed = false;
        //changed |= TClamps.RecreateIfEmpty(ref text);
        if (needsFlag == null)
        {
            needsFlag = "None";
            changed = true;
        }
        return changed;
    }
}

public class LearnManager : MonoBehaviour, IClampable
{
    public static LearnManager Instance { get; private set; }

    [SerializeField] private Telephone telephone;
    [SerializeField] private string[] flags;

    private Dictionary<string, bool> flagSystem = new Dictionary<string, bool>();

    private void Awake()
    {
        Instance = this;

        foreach (string flag in flags) flagSystem.Add(flag, false);
    }

    public void FlagToTrue(string flag)
    {
        if (!flagSystem.ContainsKey(flag)) return;
        flagSystem[flag] = true;
    }

    public async UniTask waitForFlag(string flag, CancellationTokenSource cts)
    {
        flagSystem[flag] = false;
        if (flag != "None")
        {
            while (!flagSystem[flag])
            {
                await UniTask.Yield();
            }
        }
        cts.Cancel();
    }

    public void Learn(LearnIteration[] learn)
    {
        //if (learn == null || learn.Length == 0) return;
        Dialogue[] toAdd = new Dialogue[learn.Length]; 
        for (int i = 0; i < learn.Length; i++)
        {
            CancellationTokenSource cts = new CancellationTokenSource();
            _ = waitForFlag(learn[i].needsFlag, cts);
            toAdd[i] = new Dialogue(learn[i].text, cts);
        }
        telephone.TryCall(toAdd);
    }

    private void OnValidate()
    {
        Clamp();
    }

    public bool Clamp()
    {
        return false;
    }
}
