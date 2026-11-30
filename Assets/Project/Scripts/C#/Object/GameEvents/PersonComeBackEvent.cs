using Cysharp.Threading.Tasks;
using Project.Libraries.CustomCalculations;
using Project.Libraries.TClamps;
using Project.Libraries.VisualTasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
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

    private async UniTask Move(Vector2 from, Vector2 to)
    {
        personLogic.SetAnimator(CustomCalculations.getRotateSpriteIndexByPosDelta(from, to));
        float inTime = Vector2.Distance(from, to) / Mathf.Max(_speed, 0.01f);
        await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.Lerp(f), s => personTransform.position = s, from, to, 0, inTime, CancellationToken.None);
    }

    private async UniTask<(string[], bool)> Life()
    {
        GameObject person = GameObject.Instantiate(personPrefab, _moves[0], Quaternion.identity);
        personTransform = person.transform;
        personLogic = person.GetComponent<EventPerson>();
        personLogic.Init(whatTheyNeed);

        float startTime = Time.time;
        List<string> flagResult = new List<string>();
        for (int i = 0; i < comeCount; i++)
        {
            float remaining = summaryT - (Time.time - startTime);
            if (remaining <= 0f) break;

            for (int j = 1; j < _moves.Length; j++) await Move(_moves[j - 1], _moves[j]);

            DialogueManager.Instance.AddToQueuePersistent(new Dialogue[] { new Dialogue(phrases, null) });

            int winner = await UniTask.WhenAny(UniTask.WaitForSeconds(remaining), personLogic.WaitForSuccess());
            if (winner == 1) flagResult.Add(ifSuccess[i]);

            for (int j = _moves.Length - 1; j > 0; j--) await Move(_moves[j], _moves[j - 1]);
        }

        personLogic.Destroy();
        return (flagResult.ToArray(), flagResult.Count <= howLessToPersistentEnd);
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
