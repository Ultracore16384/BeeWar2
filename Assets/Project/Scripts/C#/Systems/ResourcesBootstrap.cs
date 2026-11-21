using UnityEngine;

public class ResourcesBootstrap : MonoBehaviour
{
    public static ResourcesBootstrap Instance { get; private set; }

    private void LoadAll()
    {
        BoxGenerator.Init();
        Days.Init();
        print("ResourcesBootstrap completed successfully.");
    }

    private void Awake()
    {
        if (Instance != null && this != Instance)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        LoadAll();

        DontDestroyOnLoad(gameObject);
    }
}
