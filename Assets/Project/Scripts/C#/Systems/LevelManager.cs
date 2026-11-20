using Cysharp.Threading.Tasks;
using ScrMath;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using VslTasks;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    private void Awake()
    {
        Instance = this;
    }


}