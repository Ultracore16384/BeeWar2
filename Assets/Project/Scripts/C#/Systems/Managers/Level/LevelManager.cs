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
using System;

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

    private int _todayRight;
    private int _iteration = 0;
    private int _summaryBoxesToday;
    private float _maxTimeToday;
    private float _startedAtApplicationTime;
    private bool _run = false;
    private bool _newsSkip = false;
    private ReasonMachine _NextTurn = new ReasonMachine();

    public int iteration => _iteration;
    public Action<(string, bool)> setReason => s => _NextTurn.SetReason(s.Item1, s.Item2);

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
        _startedAtApplicationTime = Time.time;
        _summaryBoxesToday = 0;
        foreach (Cargo load in Services.daysService.getCargos()) _summaryBoxesToday += Lambdas.Sum(load.loadTypeCount);
        _maxTimeToday = Services.daysService.dayMaxTime();

        telephone = FindFirstObjectByType<Telephone>();
        freightTrain = FindFirstObjectByType<FreightTrain>();
        freightTrain.Init(Services.daysService.getCargos(), FindFirstObjectByType<BoxGrid>());
        trucks = FindObjectsByType<LoadingTruck>(FindObjectsSortMode.None);

        Begin();
    }

    private void Update()
    {
        if (Time.time - _startedAtApplicationTime > _maxTimeToday) End();
    }

    private bool CanIDoNext()
    {
        return _NextTurn.Can();
    }

    public void Next()
    {
        if (!CanIDoNext() || _run) return;

        int summary = 0;
        foreach (LoadingTruck truck in trucks) summary += truck.Next();
        _todayRight += summary;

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

    public void SkipNews()
    {
        _newsSkip = true;
    }

    private async void Begin()
    {
        _run = true;
        if (!debug)
        {
            newsText.text = Services.daysService.getNews();
            newsPanel.gameObject.SetActive(true);
            await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => newsPanel.alpha = v, true, fadeT, CancellationToken.None);
            while (!_newsSkip)
            {
                await UniTask.Yield();
            }
            await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => newsPanel.alpha = v, false, fadeT, CancellationToken.None);
            newsPanel.gameObject.SetActive(false);
            LearnManager.Instance.Learn(Services.daysService.getTodayLearn());
        }
        _run = false;
    }

    private async void End()
    {
        DayResults results = new DayResults(_summaryBoxesToday, _todayRight, Services.daysService.dayMaxTime(), Time.time - _startedAtApplicationTime, new string[] { });
        float accuracy = results.accuracy();
        bool canPass = accuracy > Services.daysService.minAccuracy();
        _run = true;
        Services.daysService.AddDay(results);
        rightDirectedProcentText.text = $"Ящиков отправлено правильно: {(int)(accuracy * 100)}%";
        beatedInTimeText.text = $"Пройдено за: {(int)(results.beatInTime / 60f)}/{(int)(results.maxTime / 60f)} минут.";
        
        verdictText.text = results.rightDirectedBoxes == results.summaryBoxes? new string("Вы хорошо справились со своей работой, продолжайте в том же духе") : canPass? new string("В этот раз начальство закрывает глаза на ваши ошибки...") : new string("В этот раз начальство НЕ станет закрывать глаза на ваши ОШИБКИ!");
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => dayResultsPanel.alpha = v, true, fadeT, CancellationToken.None);
        await UniTask.WaitForSeconds(10f);
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => dayResultsPanel.alpha = v, false, fadeT, CancellationToken.None);

        if (!canPass)
        {
            Services.endingService.setPersistentEnding("TribunalByBoxes");
            SceneTransitionManager.Instance.TransitionToScene("Ending");
            print("cannot pass");
            return;
        }
        if (Services.daysService.IsLastDay()) SceneManager.LoadScene("Ending");
        else SceneManager.LoadScene("Game");
    }
}