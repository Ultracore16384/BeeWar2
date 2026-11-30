using UnityEngine;

public interface IDaysService : IService
{
    public Cargo[] getCargos();
    public string getNews();
    public bool flag(string id);
    public float dailyProb();
    public float dayMaxTime();
    public float maxMistakeProcent();
    public MapBox[] anySituationFirstCargoLoadedWith();
    public Item[] startItems();
    public LearnIteration[] getTodayLearn();
    public IGameEvent[] getTodayEvents();
    public void AddDay(DayResults dayResults);
    public void Clear();
    public bool IsLastDay();
}
