using UnityEngine;

public class ResourcesBootstrap : MonoBehaviour
{
    private void Awake()
    {
        BoxGenerator.Init();
        Days.Init();
        print("ResourcesBootstrap completed successfully.");
    }
}
