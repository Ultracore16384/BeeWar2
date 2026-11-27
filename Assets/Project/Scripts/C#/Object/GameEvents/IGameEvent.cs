using Cysharp.Threading.Tasks;
using UnityEngine;

public interface IGameEvent : IClampable
{
    public UniTask<string> Do();
    public int WhenCargo();
}
