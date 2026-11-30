using System;
using System.Collections.Generic;
using UnityEngine;

public static class Services
{
    private static Dictionary<Type, object> _services = new Dictionary<Type, object>();

    public static IBoxGeneratorService BoxGeneratorService => Get<IBoxGeneratorService>();
    public static IDaysService daysService => Get<IDaysService>();
    public static IDefaultInstances instancesSerivce => Get<IDefaultInstances>();
    public static ISceneTransition sceneTransition => Get<ISceneTransition>();
    public static IEndingService endingService => Get<IEndingService>();

    public static void Register(IService service)
    {
        if (!_services.TryAdd(service.Realizes(), service)) Debug.LogError($"[Services] The service {service.Realizes().ToString()} has already been presented.");
        else Debug.Log($"[Services] The service {service.Realizes().ToString()} realization was registered.");
    }

    public static void Clear()
    {
        _services.Clear();
    }

    public static T Get<T>()
    {
        return (T)_services[typeof(T)];
    }
}