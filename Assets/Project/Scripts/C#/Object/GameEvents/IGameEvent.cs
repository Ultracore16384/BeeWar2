using Cysharp.Threading.Tasks;
using UnityEngine;

public interface IGameEvent : IClampable
{
    public UniTask<(string[], bool)> Do();
    public int WhenCargo();
}
