using UnityEngine;

public interface IDaysService : IService
{
    public Cargo[] getCargos();
    public string getNews();
    public bool flag(string id);
    public float dailyProb();
    public float dayMaxTime();
    public float minAccuracy();
    public MapBox[] anySituationFirstCargoLoadedWith();
    public Item[] startItems();
    public LearnIteration[] getTodayLearn();
    public IGameEvent[] getTodayEvents();
    public void AddDay(DayResults dayResults);
    public void AddFlag(string flag, bool state);
    public void Clear();
    public bool IsLastDay();
}
