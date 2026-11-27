using Cysharp.Threading.Tasks;
using Project.Libraries.TClamps;
using Project.Libraries.VisualTasks;
using System;
using System.Linq;
using System.Threading;
using UnityEngine;
using Project.Libraries.CustomCalculations;

[Serializable]
public class PersonEvent : IGameEvent
{
    [SerializeField] private string[] phrases;
    [SerializeField] private GameObject personPrefab;
    [SerializeField] private Vector2[] _moves;
    [SerializeField] private float waitingT;
    [SerializeField] private ItemType whatTheyNeed;

    [SerializeField] private string ifSuccess;
    [SerializeField] private int whenCargo;

    private Transform personTransform;
    private EventPerson personLogic;

    private async UniTask Move(Vector2[] moves)
    {
        for (int i = 1; i < moves.Length; i++)
        {
            Vector2 from = moves[i - 1];
            Vector2 to = moves[i];
            float inTime = Vector2.Distance(from, to);
            personLogic.SetAnimator(CustomCalculations.getRotateSpriteIndexByPosDelta(from, to));
            await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.Lerp(f), s => personTransform.transform.position = s, from, to, 0, inTime, CancellationToken.None);
        }
    }

    private async UniTask<string> Life()
    {
        GameObject person = GameObject.Instantiate(personPrefab, _moves[0], Quaternion.identity);
        personTransform = person.transform;
        personLogic = person.GetComponent<EventPerson>();
        await Move(_moves);
        DialogueManager.Instance.AddToQueuePersistent(new Dialogue[] { new Dialogue(phrases, null) });
        int winner = await UniTask.WhenAny(UniTask.WaitForSeconds(waitingT), personLogic.WaitForSuccess());
        await Move(_moves.Reverse().ToArray());
        personLogic.Destroy();
        return winner == 1 ? ifSuccess : "None";
    }

    public UniTask<string> Do()
    {
        return Life();
    }

    public int WhenCargo() => whenCargo;

    public bool Clamp()
    {
        bool[] mas = new bool[] { TClamps.RecreateIfEmpty(ref _moves), TClamps.ClampFloatMin(ref waitingT, 0f), TClamps.ClampIntMin(ref whenCargo, 0), TClamps.RecreateIfEmpty(ref phrases) };
        return mas.Any(b => b);
    }
}
