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
            LevelManager.Instance.setReason(("EventRuns", true));
            (string[], bool) result = await events[i].Do();
            foreach (string str in result.Item1)
            {
                Services.daysService.AddFlag(str, true);
                Debug.Log($"[GameEventsManager] Added flag {str} after event.");
            }
            if (result.Item2) SceneTransitionManager.Instance.TransitionToScene("Ending");
            LevelManager.Instance.setReason(("EventRuns", false));
        }
    }
}
