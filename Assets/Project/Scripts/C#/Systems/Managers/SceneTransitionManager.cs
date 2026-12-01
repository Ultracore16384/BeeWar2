using Cysharp.Threading.Tasks;
using Project.Libraries.TClamps;
using Project.Libraries.VisualTasks;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set;}

    [SerializeField] private GameObject FadeImg;
    [SerializeField] private UpdateMaterial UM;
    [SerializeField] private float FadeT;

    private bool _transition = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        Init();

        DontDestroyOnLoad(gameObject);
    }

    private void Init()
    {
        Clamp();
        if (FadeImg == null) FadeImg = transform.GetComponentInChildren(typeof(Image)).gameObject;
        if (UM == null) UM = (UpdateMaterial)transform.GetComponentInChildren(typeof(UpdateMaterial));
    }

    private void Start()
    {
        UM.Init();
        FadeImg.SetActive(true);
        _ = Fade(false);
    }

    public bool TransitionToScene(string sceneName)
    {
        if (_transition) return false;

        Do(sceneName);
        return true;
    }

    public bool ExitTheGame()
    {
        if (_transition) return false;

        Exit();
        return true;
    }

    private async void Exit()
    {
        _transition = true;

        await UniTask.WaitForEndOfFrame();
        UM.Init();

        await Fade(true);
        Services.sceneTransition.ExitTheGame();
    }

    private async void Do(string sceneName)
    {
        _transition = true;

        await UniTask.WaitForEndOfFrame();
        UM.Init();

        await Fade(true);

        if (Services.sceneTransition.LoadSceneAsync(sceneName, out AsyncOperation operation))
        {
            while (!operation.isDone)
            {
                await UniTask.Yield();
            }
        }

        await Fade(false);

        _transition = false;
    }

    private async UniTask Fade(bool begin)
    {
        if (begin) FadeImg.SetActive(true);

        await VisualTasks.LerpAlpha(f => VisualTasks.Lerp(f), s => UM.UpdateMat(s), begin, FadeT, CancellationToken.None);

        if (!begin) FadeImg.SetActive(false);
    }

    private void OnValidate()
    {
        if (Clamp()) Debug.LogError($"[SceneTransitionManager] Have unacceptable input. Clamping.");
    }

    public bool Clamp()
    {
        bool[] Try = new bool[] { TClamps.ClampFloatMin(ref FadeT, 0f) };
        return Try.Any(b => b);
    }
}
