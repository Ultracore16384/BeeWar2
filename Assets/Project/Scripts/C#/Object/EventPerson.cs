using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.EventSystems;
using VslTasks;

public class EventPerson : MonoBehaviour
{
    [SerializeField] private Vector2 move1;
    [SerializeField] private Vector2 move2;
    [SerializeField] private float duration = 2f;

    private bool allgood = false;
    private CancellationToken _cts;

    private void OnEnable()
    {
        _cts = gameObject.GetCancellationTokenOnDestroy();
        Lifetime();
    }

    private async UniTask MoveTo(Vector2 to)
    {
        await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.Lerp(f), pos => transform.position = pos, transform.position, to, transform.position.z, duration, _cts);
    }

    private void SetPPP()
    {
        allgood = true;
    }

    public void Check()
    {
        if (ViewManager.Instance.pickedSomeThing() && ViewManager.Instance.curPicked.TryGetComponent<VItem>(out VItem vitem) && vitem.item.type == ItemType.Humanitary)
        {
            SetPPP();
            Destroy(ViewManager.Instance.curPicked);
        }
    }

    private async UniTask awtergrae()
    {
        float end = Time.time + 30f;
        while (Time.time < end)
        {
            if (allgood) break;
            await UniTask.Yield();
        }
    }

    private async void Lifetime()
    {
        await MoveTo(move1);
        DialogueSystem.Instance.AddToQueue(new string[] { "Срочно нужны медикаменты! В цеху раненные!" });
        await awtergrae();
        if (allgood) LevelManager.Instance.asdkg("SoldierHelped");
        await MoveTo(move2);
    }
}