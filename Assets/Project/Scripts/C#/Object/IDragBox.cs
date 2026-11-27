using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public interface IDragBox
{
    public void Init(Box box, CancellationTokenSource wasTaken);
    public bool TryTake(out Box info);
    public void Destroy();
    public Vector2 GetPosition();
    public void SetScale(Vector3 scale);
    public void SetPosition(Vector2 pos);
    public void AddForce(Vector2 force);
}
