using Cysharp.Threading.Tasks;
using Project.Libraries.Lambdas;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using Project.Libraries.VisualTasks;
using Project.Libraries.TClamps;
using UnityEngine.Events;

public class LevelManager : MonoBehaviour, IClampable
{
    public static LevelManager Instance;

    [SerializeField] private bool debug;

    [Header("Новости")]
    [SerializeField] private CanvasGroup newsPanel;
    [SerializeField] private TMP_Text newsText;

    [Header("Результаты дня")]
    [SerializeField] private CanvasGroup dayResultsPanel;
    [SerializeField] private TMP_Text rightDirectedProcentText;
    [SerializeField] private TMP_Text beatedInTimeText;
    [SerializeField] private TMP_Text verdictText;

    [Header("Параметры")]
    [SerializeField] private int minMistakesForCall = 1;

    [Header("Эвенты")]
    [SerializeField] private UnityEvent nextCargo;

    [Header("Визуально")]
    [SerializeField] private float fadeT;

    private Telephone telephone;
    private FreightTrain freightTrain;
    private LoadingTruck[] trucks;

    private List<string> todayFlags = new List<string>();
    private int todayRight;
    private int _iteration = 0;
    private int summaryBoxesToday;
    private float maxTimeToday;
    private bool run = false;
    private Dictionary<string, bool> ReasonsWhyICannotGetNextCargo = new Dictionary<string, bool>();

    public int iteration => _iteration;

    void OnValidate()
    {
        if (Clamp()) Debug.LogError("[LevelManager] Have unacceptable parameters in Inspector!");
    }

    public bool Clamp()
    {
        bool[] Try = new bool[] { TClamps.ClampIntMin(ref minMistakesForCall, 1), TClamps.ClampFloatMin(ref fadeT, 0f) };
        return Try.Any(b => b);
    }

    private void Awake()
    {
        Clamp();
        Instance = this;
    }

    private void Start()
    {
        summaryBoxesToday = 0;
        foreach (Cargo load in Services.daysService.getCargos()) summaryBoxesToday += Lambdas.Sum(load.loadTypeCount);
        maxTimeToday = Services.daysService.dayMaxTime();

        telephone = FindFirstObjectByType<Telephone>();
        freightTrain = FindFirstObjectByType<FreightTrain>();
        freightTrain.Init(Services.daysService.getCargos(), FindFirstObjectByType<BoxGrid>());
        trucks = FindObjectsByType<LoadingTruck>(FindObjectsSortMode.None);

        Begin();
    }

    private void Update()
    {
        if (Time.time > maxTimeToday) End();
    }

    private bool CanIDoNext()
    {
        foreach (string key in ReasonsWhyICannotGetNextCargo.Keys) if (ReasonsWhyICannotGetNextCargo[key]) return false;
        return true;
    }

    public void Next()
    {
        if (!CanIDoNext() || run) return;

        int summary = 0;
        foreach (LoadingTruck truck in trucks) summary += truck.Next();
        todayRight += summary;

        if (_iteration >= Services.daysService.getCargos().Length)
        {
            End();
            return;
        }

        if (_iteration > 0 && Lambdas.Sum(Services.daysService.getCargos()[_iteration - 1].loadTypeCount) - summary >= minMistakesForCall) telephone.TryCall(new Dialogue[] { new Dialogue(new string[] { "Получатели груза с твоего склада сообщают, что им пришли совершенно не их заказы!", "Как это понимать?!" }, null) });

        freightTrain.Next();
        nextCargo.Invoke();
        _iteration++;
    }

    public void AddFlag(string flag)
    {
        todayFlags.Add(flag);
    }

    private async void Begin()
    {
        run = true;
        if (!debug)
        {
            newsText.text = Services.daysService.getNews();
            newsPanel.gameObject.SetActive(true);
            await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => newsPanel.alpha = v, true, fadeT, CancellationToken.None);
            await UniTask.WaitForSeconds(10f);
            await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => newsPanel.alpha = v, false, fadeT, CancellationToken.None);
            newsPanel.gameObject.SetActive(false);
            LearnManager.Instance.Learn(Services.daysService.getTodayLearn());
        }
        run = false;
    }

    private async void End()
    {
        DayResults results = new DayResults(summaryBoxesToday, todayRight, Services.daysService.dayMaxTime(), Time.time, todayFlags.ToArray());
        if (1f - results.accuracy() > Services.daysService.maxMistakeProcent())
        {
            Services.endingService.setPersistentEnding("Tribunal");
            SceneTransitionManager.Instance.TransitionToScene("Ending"); 
            return;
        }
        run = true;
        Services.daysService.AddDay(results);
        rightDirectedProcentText.text = $"Ящиков отправлено правильно: {(int)(results.rightDirectedBoxes / (float)Mathf.Max(1, results.summaryBoxes) * 100)}%";
        beatedInTimeText.text = $"Пройдено за: {(int)(results.beatInTime / 60f)}/{(int)(results.maxTime / 60f)} минут.";
        verdictText.text = results.rightDirectedBoxes == results.summaryBoxes? new string("Вы хорошо справились со своей работой, продолжайте в том же духе") : new string("В этот раз начальство закрывает глаза на ваши ошибки...");
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => dayResultsPanel.alpha = v, true, fadeT, CancellationToken.None);
        await UniTask.WaitForSeconds(10f);
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => dayResultsPanel.alpha = v, false, fadeT, CancellationToken.None);
        if (Services.daysService.IsLastDay()) SceneManager.LoadScene("Ending");
        else SceneManager.LoadScene("Game");
    }

    public void SetReason(string reason, bool state)
    {
        if (ReasonsWhyICannotGetNextCargo.ContainsKey(reason)) ReasonsWhyICannotGetNextCargo[reason] = state;
        else ReasonsWhyICannotGetNextCargo.Add(reason, state);
    }
}