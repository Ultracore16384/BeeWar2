using UnityEngine;

public interface IEndingService : IService
{
    public Ending getEnding();
    public void setPersistentEnding(string name);
}
