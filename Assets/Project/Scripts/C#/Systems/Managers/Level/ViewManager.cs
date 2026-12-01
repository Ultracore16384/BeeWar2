using Cysharp.Threading.Tasks;
using Project.Libraries.ScreenMath;
using System.Threading;
using UnityEngine;
using Project.Libraries.VisualTasks;
using UnityEngine.UI;
using Project.Libraries.CustomCalculations;
using System.Collections.Generic;
using System;
using System.Linq;
using TMPro;
using UnityEngine.Events;
using System.Threading.Tasks;

public class ViewManager : MonoBehaviour
{
    public static ViewManager Instance { get; private set; }

    [SerializeField] private Sprite listDamaged;
    [SerializeField] private Sprite listBase;

    [SerializeField] private GameObject[] Instruments;

    [SerializeField] private GameObject ItemPrefab;

    [SerializeField] private UIHolder left;
    [SerializeField] private GameObject itemsParent;
    [SerializeField] private GameObject checkPanel;
    [SerializeField] public RectTransform boxImg;
    [SerializeField] private RectTransform listImg;
    [SerializeField] private UnityEvent OnView;

    private Quaternion _targetRotation;
    private Vector2 _velocity;

    private TMP_Text listText;
    private Image boxImgImage;

    private BoxGrid fromGrid;
    private Box curBox;
    private GameObject curPicked;
    private bool run = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        listText = listImg.GetComponentInChildren<TMP_Text>();
        boxImgImage = boxImg.GetComponent<Image>();

        for (int i = 0; i < Instruments.Length; i++)
        {
            GameObject instantiated = Instantiate(Instruments[i], itemsParent.transform);
            left.AddToStack(instantiated);
        }

        foreach (Item item in Services.daysService.startItems())
        {
            GameObject instantiated = InstantiateItem(item, Vector2.zero).gameObject;
            left.AddToStack(instantiated);
        }
    }
    
    private void Update()
    {
        if (pickedSomeThing())
        {
            RectTransform rect = curPicked.GetComponent<RectTransform>();
            _targetRotation = Quaternion.Euler(0, 0, _targetRotation.eulerAngles.z + (Input.mouseScrollDelta.y * 20f));
            rect.position = Vector2.SmoothDamp(rect.position, Input.mousePosition, ref _velocity, 0.5f);
            rect.rotation = Quaternion.Lerp(rect.rotation, _targetRotation, 0.2f);
        }

        if (Input.GetMouseButtonDown(0) && pickedSomeThing() && isInstrument(out IInstrument inst)) inst.Do();
    }

    public bool isBoxBuilded()
    {
        return boxImg.gameObject.activeSelf;
    }

    public bool isActive()
    {
        return checkPanel.activeSelf;
    }

    public bool isInstrument(out IInstrument instrument)
    {
        IEnumerable<IInstrument> ie = curPicked.GetComponents<MonoBehaviour>().Where(c => c is IInstrument).Cast<IInstrument>();
        instrument = ie.FirstOrDefault();
        return ie.Any();
    }

    public bool isItem(out VItem item)
    {
        item = null;
        if (pickedSomeThing() && curPicked.TryGetComponent(out item)) return true;
        return false;
    }

    public bool pickedSomeThing()
    {
        return curPicked != null && curPicked.activeSelf;
    }

    public bool areWePickedIt(GameObject toCompare)
    {
        return curPicked == toCompare;
    }

    private VItem InstantiateItem(Item item, Vector3 position)
    {
        VItem created = Instantiate(ItemPrefab, position, Quaternion.identity, itemsParent.transform).GetComponent<VItem>();
        created.Init(item, curBox != null? curBox.onMap.name: "");
        return created;
    }

    private void SetDataList(Box box)
    {
        listText.text = box.data.letter;
        listImg.GetComponent<Image>().sprite = box.data.letter != "" ? listBase : listDamaged;
    }

    public async void TryClose()
    {
        if (!isActive() || run || pickedSomeThing()) return;

        for (int i = 0; i < itemsParent.transform.childCount; i++)
        {
            GameObject obj = itemsParent.transform.GetChild(i).gameObject;
            if (!obj.activeSelf) continue;

            left.AddToStack(obj);
        }
        if (curBox != null && isBoxBuilded()) fromGrid.AddBoxes(new Box[] { curBox });
        curBox = null;
        await closeView();
        boxImg.gameObject.SetActive(false);
        listImg.gameObject.SetActive(false);
    }

    public bool TryBrokeBox()
    {
        if (!isBoxBuilded() || curBox == null || !isActive()) return false;

        boxImg.gameObject.SetActive(false);
        InstantiateItem(curBox.onMap.boxDown[(int)curBox.data.load].massive[0], boxImg.position);
        InstantiateItem(curBox.onMap.boxUp, boxImg.position);
        curBox = null;
        return true;
    }

    private void BuildBox(Box box)
    {
        if (curBox != null || box == null) return;
        curBox = box;
        boxImg.gameObject.SetActive(true);
        boxImgImage.sprite = box.onMap.icon;
        listImg.gameObject.SetActive(true);
        SetDataList(curBox);
    }

    public bool TryBuildBox()
    {
        if (!isActive() || isBoxBuilded()) return false;

        Dictionary<string, VItem> boxDowns = new Dictionary<string, VItem>();
        List<VItem> boxUps = new List<VItem>();
        for (int i = 0; i < itemsParent.transform.childCount; i++)
        {
            GameObject obj = itemsParent.transform.GetChild(i).gameObject;
            if (!obj.activeInHierarchy) continue;
            if (obj.TryGetComponent<VItem>(out VItem component))
            {
                if (component.item.type == ItemType.Other)
                {
                    boxUps.Add(component);
                    continue;
                }

                string id = component.GetId();
                boxDowns.TryAdd(id, component);
            }
        }

        bool finded = false;
        GameObject boxUp = null;
        VItem boxDown = null;
        foreach (VItem v in boxUps.ToArray())
        {
            string id = v.GetId();
            if (!boxDowns.ContainsKey(id)) continue;

            boxUp = v.gameObject;
            boxDown = boxDowns[id];
            finded = true;
            break;
        }
        if (!finded || !boxUp || !boxDown) return false;

        BuildBox(Services.BoxGeneratorService.Generate(boxDown.GetId(), "", boxDown.item.type));
        Destroy(boxUp);
        Destroy(boxDown.gameObject);
        return true;
    }

    public ItemType pickedT() => pickedSomeThing() ? curPicked.GetComponent<VItem>().item.type : ItemType.Other;

    public bool TryChoose(GameObject obj)
    {
        if (pickedSomeThing()) return false;
        curPicked = obj;
        return true;
    }

    public bool TryRemove(out GameObject obj)
    {
        obj = null;
        if (!pickedSomeThing() || run) return false;
        obj = curPicked;
        curPicked = null;
        return true;
    }

    public bool TryRemove(GameObject obj)
    {
        if (!pickedSomeThing() || !areWePickedIt(obj)) return false;
        curPicked = null;
        return true;
    }

    public bool TryView(Box box, Vector2 worldPos, BoxGrid fromGrid)
    {
        if (isActive() || run) return false;
        this.fromGrid = fromGrid;
        BuildBox(box);
        View(worldPos);
        return true;
    }

    public void TryView()
    {
        TryView(null, Vector2.zero, FindFirstObjectByType<BoxGrid>());
    }

    private async void View(Vector2 worldPos)
    {
        run = true;
        checkPanel.SetActive(true);
        if (curBox != null) ViewBox(curBox, worldPos);
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => checkPanel.GetComponent<CanvasGroup>().alpha = v, true, 0.5f, CancellationToken.None);
        run = false;
        OnView.Invoke();
    } 

    private void ViewBox(Box box, Vector2 worldPos)
    {   
        boxImg.position = ScreenMath.worldToCanvas(worldPos);

        Vector2 factSize = CustomCalculations.needSizeWithSprite(box.onMap.icon);
        float zRotationTo = factSize.x > factSize.y ? 90f : 0f;

        _ = VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SLerp(f), setPos: v => boxImg.localScale = v, factSize * 0.01f, factSize * 4f, 1f, 1f, CancellationToken.None);
        _ = VisualTasks.LerpQuaternion(f => VisualTasks.SLerp(f), setQ: v => boxImg.rotation = v, Quaternion.identity, Quaternion.Euler(0, 0, zRotationTo), 1f, CancellationToken.None);
        _ = VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SLerp(f), setPos: v => boxImg.position = v, boxImg.position, new Vector2(Screen.width / 2f, Screen.height / 2f), 0f, 1f, CancellationToken.None);
    }

    private async UniTask closeView()
    {
        run = true;
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => checkPanel.GetComponent<CanvasGroup>().alpha = v, false, 0.5f, CancellationToken.None);
        checkPanel.SetActive(false);
        run = false;
    }
}
