using Cysharp.Threading.Tasks;
using Lmbds;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using VslTasks;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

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

    [Header("ЯЩасОткинусь")]
    [SerializeField] private GameObject person;

    private Telephone telephone;
    private FreightTrain freightTrain;
    private LoadingTruck[] trucks;

    private List<string> Listsdawer = new List<string>();
    private int todayRight;
    private int iteration = 0;
    private int summaryBoxesToday;
    private bool run = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        summaryBoxesToday = Days.getCargos().Sum(x => x.loadTypeCount?.Sum() ?? 0);

        telephone = FindFirstObjectByType<Telephone>();
        freightTrain = FindFirstObjectByType<FreightTrain>();
        freightTrain.Init(Days.getCargos(), FindFirstObjectByType<BoxGrid>());
        trucks = FindObjectsByType<LoadingTruck>(FindObjectsSortMode.None);

        Begin();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K)) person.SetActive(true);
    }

    public void Next()
    {
        if (run) return;
        if (iteration >= Days.getCargos().Length)
        {
            End(new DayResults(summaryBoxesToday, todayRight, 300f, Time.time, Listsdawer.ToArray()));
            return;
        }

        int summary = 0;
        foreach (LoadingTruck truck in trucks) summary += truck.Next();
        todayRight += summary;
        if (Lambdas.Sum(Days.getCargos()[iteration].loadTypeCount) - summary >= minMistakesForCall) telephone.TryCall(new string[] { "Получатели груза с твоего склада сообщают, что им пришли совершенно не их заказы!", "Как это понимать?!" });

        freightTrain.Next();
        iteration++;
    }

    private async void Begin()
    {
        run = true;
        newsText.text = Days.getNews();
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => newsPanel.alpha = v, true, 0.5f, CancellationToken.None);
        await UniTask.WaitForSeconds(10f);
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => newsPanel.alpha = v, false, 0.5f, CancellationToken.None);
        run = false;
    }

    private async void End(DayResults results)
    {
        run = true;
        Days.AddDay(results);
        rightDirectedProcentText.text = $"Ящиков отправлено правильно: {(int)(results.rightDirectedBoxes / (float)results.summaryBoxes * 100)}%";
        beatedInTimeText.text = $"Пройдено за: {(int)(results.beatInTime / 60f)}/{(int)(results.maxTime / 60f)} минут.";
        verdictText.text = $"В этот раз начальство закрывает глаза на ваши ошибки...";
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => dayResultsPanel.alpha = v, true, 0.5f, CancellationToken.None);
        await UniTask.WaitForSeconds(10f);
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => dayResultsPanel.alpha = v, false, 0.5f, CancellationToken.None);
        SceneManager.LoadScene("Game");
    }

    public void asdkg(string what)
    {
        Listsdawer.Add(what);
    }
}