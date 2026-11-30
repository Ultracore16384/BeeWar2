using System.Collections.Generic;
using UnityEngine;

public class GameEventsManager : MonoBehaviour
{
    public static GameEventsManager Instance { get; private set; }

    private Dictionary<int, IGameEvent> events = new Dictionary<int, IGameEvent>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        foreach (IGameEvent ev in Services.daysService.getTodayEvents())
        {
            ev.Clamp();
            events.Add(ev.WhenCargo(), ev);
        }
    }

    public async void Next()
    {
        int i = LevelManager.Instance.iteration;
        if (events.ContainsKey(i))
        {
            LevelManager.Instance.SetReason("EventRuns", true);
            (string[], bool) result = await events[i].Do();
            foreach (string str in result.Item1) LevelManager.Instance.AddFlag(str);
            if (result.Item2) SceneTransitionManager.Instance.TransitionToScene("Ending");
            LevelManager.Instance.SetReason("EventRuns", false);
        }
    }
}
