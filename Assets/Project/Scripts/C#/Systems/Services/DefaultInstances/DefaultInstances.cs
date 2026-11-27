using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[Serializable]
public class DefaultInstances : IDefaultInstances, IClampable
{
    [SerializeField] private string ResourcesToInstances;
    [SerializeField] private string[] toRegister;

    private Dictionary<Type, object> instances = new Dictionary<Type, object>();

    public void Init(object[] inject)
    {
        object[] onResources = Resources.LoadAll(ResourcesToInstances);
        Dictionary<Type, object> presented = new Dictionary<Type, object>();
        foreach (object obj in onResources)
        {
            Type type = obj.GetType();
            if (presented.ContainsKey(type))
            {
                Debug.LogError($"[DefaultInstances] Resources folder (Resources\\{ResourcesToInstances}) have many objects of type {type.ToString()}");
                continue;
            }
            //Debug.LogWarning(type);
            presented.Add(type, obj);
        }

        foreach (string reg in toRegister)
        {
            Type type = Type.GetType(reg);
            if (type == null)
            {
                Debug.LogError($"[DefaultInstances] The type {reg} are not exists!");
                continue;
            }
            if (instances.ContainsKey(type))
            {
                Debug.LogError($"[DefaultInstances] There are already exists instance for {type.ToString()}!");
                continue;
            }
            if (!presented.ContainsKey(type))
            {
                Debug.LogError($"[DefaultInstances] There are no object {type.ToString()} in the resources folder (Resources\\{ResourcesToInstances})");
                continue;
            }

            instances.Add(type, presented[type]);
        }
    }

    public T Default<T>(T obj) where T : UnityEngine.Object
    {
        Type type = typeof(T);
        //Debug.LogWarning(obj != null);
        if (obj != null || !instances.ContainsKey(type)) return obj;
        //Debug.LogWarning(2);
        return (T)instances[type];
    }

    public bool Clamp()
    {
        return false;
    }

    public Type Realizes() => typeof(IDefaultInstances);
    public Type[] WhatINeed() => new Type[] { };
}
