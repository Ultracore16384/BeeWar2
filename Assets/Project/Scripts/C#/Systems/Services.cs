using System;
using System.Collections.Generic;
using UnityEngine;

public static class Services
{
    private static Dictionary<Type, object> _services = new Dictionary<Type, object>();

    public static IBoxGeneratorService BoxGeneratorService => (IBoxGeneratorService)Get(typeof(IBoxGeneratorService));
    public static IDaysService daysService => (IDaysService)Get(typeof(IDaysService));
    public static IDefaultInstances instancesSerivce => (IDefaultInstances)Get(typeof(IDefaultInstances));

    public static void Register(IService service)
    {
        if (!_services.TryAdd(service.Realizes(), service)) Debug.LogError($"[Services] The service {service.Realizes().ToString()} has already been presented.");
    }

    public static void Clear()
    {
        _services.Clear();
    }

    public static object Get(Type type)
    {
        return _services[type];
    }
}