using UnityEngine;

public class ResourcesBootstrap : MonoBehaviour
{
    private void Awake()
    {
        BoxGenerator.Init();
        print("ResourcesBootstrap completed successfully.");
    }
}
