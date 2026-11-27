using UnityEngine;

public interface IDefaultInstances : IService
{
    public T Default<T>(T obj) where T : UnityEngine.Object;
}
