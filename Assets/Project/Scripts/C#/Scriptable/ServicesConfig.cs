using Project.Libraries.TClamps;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public struct IRealizationSerializable : IClampable
{
    [Delayed][SerializeField] public string type;
    [SerializeReference] public object configured;

    public bool Clamp()
    {
        if (type == null)
        {
            type = "";
            return true;
        }
        return false;
    }
}

[CreateAssetMenu(fileName = "ServicesConfig", menuName = "Config/ServicesConfig")]
public class ServicesConfig : ScriptableObject, IClampable
{
    private const string Plug = "PlugService";

    [SerializeField] private IRealizationSerializable[] ServicesToLoad;

    private void OnValidate()
    {
        if (Clamp()) Debug.LogWarning($"Экземпляр ServicesConfig ({this.name}) был изменен с недопустимыми параметрами! Выполнено зажатие значений.");
    }

    public bool Clamp()
    {
        bool bl = TClamps.RecreateWithClampIfEmpty(ref ServicesToLoad);
        List<IRealizationSerializable> temp = new List<IRealizationSerializable>();
        foreach (IRealizationSerializable service in ServicesToLoad)
        {
            service.Clamp();
            Type type = Type.GetType(service.type);

            IRealizationSerializable toAdd = service;
            if (type == null || !typeof(IService).IsAssignableFrom(type))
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
        int oldLen = ServicesToLoad.Length;
        ServicesToLoad = temp.ToArray();

        return bl || oldLen != ServicesToLoad.Length;
    }

    public IService[] Get()
    {
        Clamp();
        IService[] result = new IService[ServicesToLoad.Length];
        for (int i = 0; i < result.Length; i++) result[i] = (IService)ServicesToLoad[i].configured;
        return result;
    }
}
