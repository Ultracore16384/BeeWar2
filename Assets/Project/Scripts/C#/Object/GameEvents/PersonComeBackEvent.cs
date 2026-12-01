using Cysharp.Threading.Tasks;
using Project.Libraries.CustomCalculations;
using Project.Libraries.TClamps;
using Project.Libraries.VisualTasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class PersonComeBackEvent : IGameEvent, IClampable
{
    [SerializeField] private string[] phrases;
    [SerializeField] private GameObject personPrefab;
    [SerializeField] private Vector2[] _moves;
    [SerializeField] private float _speed;
    [SerializeField] private float summaryT;
    [SerializeField] private string whatTheyNeed;
    [SerializeField] private int comeCount;

    [SerializeField] private int howLessToPersistentEnd;
    [SerializeField] private string[] ifSuccess;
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

    private async UniTask Timer(float to)
    {
        float startTime = Time.time;
        while (Time.time < to)
        {
            await UniTask.Yield();
        }
    }

    private async UniTask<(string[] flags, bool success)> Life()
    {
        GameObject person = GameObject.Instantiate(personPrefab, _moves[0], Quaternion.identity);
        personTransform = person.transform;
        personLogic = person.GetComponent<EventPerson>();
        personLogic.Init(whatTheyNeed);

        float toT = Time.time + summaryT;

        Vector2[] reversedMoves = _moves.Reverse().ToArray();

        List<string> flagResult = new List<string>();
        DialogueManager.Instance.AddToQueuePersistent(new Dialogue[] { new Dialogue(phrases, null) });

        for (int i = 0; i < comeCount; i++)
        {
            await Move(_moves);
            int winner = await UniTask.WhenAny(Timer(toT), personLogic.WaitForSuccess(CancellationToken.None));
            if (winner == 0)
            {
                break;
            }
            if (personLogic.Init(whatTheyNeed)) flagResult.Add(ifSuccess[i]);
            await Move(reversedMoves);
        }
        await Move(reversedMoves);
        GameObject.Destroy(person);

        return (flagResult.ToArray(), flagResult.Count < howLessToPersistentEnd);
    }


    public UniTask<(string[], bool)> Do()
    {
        Clamp();
        return Life();
    }

    public int WhenCargo() => whenCargo;

    public bool Clamp()
    {
        bool[] mas = new bool[] { TClamps.RecreateIfEmpty(ref _moves), TClamps.ClampFloatMin(ref summaryT, 0f), TClamps.ClampFloatMin(ref _speed, 0.1f), TClamps.RecreateIfEmpty(ref phrases), TClamps.ClampIntMin(ref whenCargo, 0), TClamps.ClampIntMin(ref comeCount, 0), TClamps.ClampIntMin(ref howLessToPersistentEnd, 0) };
        return mas.Any(b => b);
    }
}
