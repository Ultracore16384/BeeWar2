using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using Project.Libraries.VisualTasks;
using Project.Libraries.TClamps;

public class LoadingTruck : MonoBehaviour, IClampable
{
    [SerializeField] private LoadingZone loadingZone;

    [SerializeField] private float summaryMovesIn = 6f;
    [SerializeField] private Vector2 shift;

    private Vector2 start;
    private Vector2 end;
    private Animator _animator;

    private void Awake()
    {
        start = transform.position;
        end = start + shift;
    }

    private void Start()
    {
        if (!loadingZone) loadingZone = GetComponentInChildren<LoadingZone>();
        _animator = GetComponent<Animator>();
    }

    public int Next()
    {
        _ = Move();
        return loadingZone.Check();
    }

    private async UniTask Move()
    {
        LevelManager.Instance.setReason(($"LoadingTruck{gameObject.GetInstanceID().ToString()}Moves", true));
        _animator.SetBool("Moving", true);
        loadingZone.SetActive(false);
        transform.localScale = new Vector3(1f, 1f, 1f);
        await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SILerp(f), setPos: v => transform.position = v, start, end, 0f, summaryMovesIn * 0.5f, CancellationToken.None);
        transform.localScale = new Vector3(-1f, 1f, 1f);
        await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SILerp(f), setPos: v => transform.position = v, end, start, 0f, summaryMovesIn * 0.5f, CancellationToken.None);
        transform.localScale = new Vector3(1f, 1f, 1f);
        loadingZone.SetActive(true);
        LevelManager.Instance.setReason(($"LoadingTruck{gameObject.GetInstanceID().ToString()}Moves", false));
        _animator.SetBool("Moving", false);
    }

    private void OnValidate()
    {
        if (Clamp()) Debug.LogError($"[LoadingTruck] Unacceptable input. Clamping.");
    }

    public bool Clamp()
    {
        return TClamps.ClampFloatMin(ref summaryMovesIn, 0f);
    }
}
