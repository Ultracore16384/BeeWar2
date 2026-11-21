using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [SerializeField] private int minMistakesForCall = 1;

    private Telephone telephone;
    private FreightTrain freightTrain;
    private LoadingTruck[] trucks;

    private Day todayData;
    private int todayMistakes;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        todayData = Days.get(0);

        telephone = FindFirstObjectByType<Telephone>();
        freightTrain = FindFirstObjectByType<FreightTrain>();
        freightTrain.Init(todayData.cargos, FindFirstObjectByType<BoxGrid>());
        trucks = FindObjectsByType<LoadingTruck>(FindObjectsSortMode.None);
    }

    public void Next()
    {
        int mistakesSummary = 0;
        foreach (LoadingTruck truck in trucks) mistakesSummary += truck.Next();
        todayMistakes += mistakesSummary;
        if (mistakesSummary > minMistakesForCall) telephone.TryCall(new string[] { "Получатели груза с твоего склада сообщают, что им пришли совершенно не их заказы!", "Как это понимать?!" });

        freightTrain.Next();
    }
}