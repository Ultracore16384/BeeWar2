using System;
using UnityEngine;

[Serializable]
public class PlugService : IPlugService
{
    public void Init(object[] toInject)
    {

    }

    public Type[] WhatINeed() => new Type[] { };
    public Type Realizes() => typeof(IPlugService);
}
