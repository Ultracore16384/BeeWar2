using UnityEngine;

public interface IDaysService : IService
{
    public Cargo[] getCargos();
    public string getNews();
    public bool flag(string id);
    public float dailyProb();
    public float dayMaxTime();
    public LearnIteration[] getTodayLearn();
    public IGameEvent[] getTodayEvents();
    public void AddDay(DayResults dayResults);
}
