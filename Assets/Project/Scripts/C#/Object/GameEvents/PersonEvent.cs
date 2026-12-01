using Cysharp.Threading.Tasks;
using Project.Libraries.TClamps;
using Project.Libraries.VisualTasks;
using System;
using System.Linq;
using System.Threading;
using UnityEngine;
using Project.Libraries.CustomCalculations;

[Serializable]
public class PersonEvent : IGameEvent, IClampable
{
    [SerializeField] private string[] phrases;
    [SerializeField] private GameObject personPrefab;
    [SerializeField] private Vector2[] _moves;
    [SerializeField] private float waitingT;
    [SerializeField] private string whatTheyNeed;
    [SerializeField] private float _speed;
    [SerializeField] private bool endPersistentIfSuccess;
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
            float inTime = Vector2.Distance(from, to) / _speed;
            personLogic.SetAnimator(CustomCalculations.getRotateSpriteIndexByPosDelta(from, to));
            await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.Lerp(f), s => personTransform.transform.position = s, from, to, 0, inTime, CancellationToken.None);
        }
    }

    private async UniTask<(string[], bool)> Life()
    {
        GameObject person = GameObject.Instantiate(personPrefab, _moves[0], Quaternion.identity);        
        personTransform = person.transform;
        personLogic = person.GetComponent<EventPerson>();
        personLogic.Init(whatTheyNeed);
        await Move(_moves);
        DialogueManager.Instance.AddToQueuePersistent(new Dialogue[] { new Dialogue(phrases, null) });
        int winner = await UniTask.WhenAny(UniTask.WaitForSeconds(waitingT), personLogic.WaitForSuccess(CancellationToken.None));
        await Move(_moves.Reverse().ToArray());
        personLogic.Destroy();

        (string[], bool) result;
        result.Item1 = winner == 1 ? new string[] { ifSuccess } : new string[] { };
        result.Item2 = endPersistentIfSuccess && winner == 1;
        return result;
    }

    public UniTask<(string[], bool)> Do()
    {
        Clamp();
        return Life();
    }

    public int WhenCargo() => whenCargo;

    public bool Clamp()
    {
        bool[] mas = new bool[] { TClamps.RecreateIfEmpty(ref _moves), TClamps.ClampFloatMin(ref waitingT, 0f), TClamps.ClampIntMin(ref whenCargo, 0), TClamps.RecreateIfEmpty(ref phrases), TClamps.ClampFloatMin(ref _speed, 0f) };
        return mas.Any(b => b);
    }
}
