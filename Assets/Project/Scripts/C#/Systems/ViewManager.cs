using Cysharp.Threading.Tasks;
using ScrMath;
using System.Threading;
using UnityEngine;
using VslTasks;
using UnityEngine.UI;
using CustCalculations;
using System.Collections.Generic;
using System;
using System.Linq;
using TMPro;

public class ViewManager : MonoBehaviour
{
    public static ViewManager Instance { get; private set; }

    [SerializeField] private GameObject[] Instruments;

    [SerializeField] private GameObject ItemPrefab;

    [SerializeField] private UIHolder left;
    [SerializeField] private GameObject itemsParent;
    [SerializeField] private GameObject checkPanel;
    [SerializeField] public RectTransform boxImg;
    [SerializeField] private RectTransform listImg;

    private TMP_Text listText;
    private Image boxImgImage;

    private Box curBox;
    public GameObject curPicked;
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
    }

    private void Update()
    {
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
        created.Init(item);
        return created;
    }

    private void SetDataList(Box box)
    {
        listImg.parent = boxImg;
        listText.text = box.data.letter;
        listImg.localPosition = box.onMap.dataListShiftPixels;
        listImg.gameObject.SetActive(box.onMap.haveDataList);
    }

    public async void TryView(Box box, Vector2 worldPos)
    {
        if (isActive() || run) return;
        await ViewBox(box, worldPos);
    }

    public async void TryClose()
    {
        for (int i = 0; i < itemsParent.transform.childCount; i++) if (itemsParent.transform.GetChild(i).gameObject.activeSelf) return;
        if (!isActive() || run || !isBoxBuilded()) return;
        await closeView();
    }

    public bool TryBrokeBox()
    {
        if (!isBoxBuilded()) return false;

        boxImg.gameObject.SetActive(false);
        InstantiateItem(curBox.onMap.boxDown[(int)curBox.data.load].massive[0], boxImg.position);
        listImg.parent = InstantiateItem(curBox.onMap.boxUp, boxImg.position).transform;
        return true;
    }

    public bool TryBuildBox()
    {
        if (isBoxBuilded()) return false;

        SetDataList(curBox);
        for (int i = 0; i < itemsParent.transform.childCount; i++)
        {
            Transform child = itemsParent.transform.GetChild(i);
            if (child.tag == "VItem") Destroy(child.gameObject);
        }
        boxImg.gameObject.SetActive(true);
        return true;
    }

    public bool TryChoose(GameObject obj)
    {
        if (pickedSomeThing()) return false;
        curPicked = obj;
        return true;
    }

    public bool TryRemove(GameObject obj)
    {
        if (!pickedSomeThing() || !areWePickedIt(obj)) return false;
        curPicked = null;
        return true;
    }

    private async UniTask ViewBox(Box box, Vector2 worldPos)
    {
        run = true;
        curBox = box;
        SetDataList(box);
        checkPanel.SetActive(true);
        boxImgImage.sprite = box.onMap.icon;
        boxImg.position = ScreenMath.worldToCanvas(worldPos);

        Vector2 factSize = CustomCalculations.needSizeWithSprite(box.onMap.icon);
        float zRotationTo = factSize.x > factSize.y ? 90f : 0f;

        VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SLerp(f), setPos: v => boxImg.localScale = v, factSize * 0.01f, factSize * 4f, 1f, 1f, CancellationToken.None);
        VisualTasks.LerpQuaternion(f => VisualTasks.SLerp(f), setQ: v => boxImg.rotation = v, Quaternion.identity, Quaternion.Euler(0, 0, zRotationTo), 1f, CancellationToken.None);
        VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SLerp(f), setPos: v => boxImg.position = v, boxImg.position, new Vector2(Screen.width / 2f, Screen.height / 2f), 0f, 1f, CancellationToken.None);

        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => checkPanel.GetComponent<CanvasGroup>().alpha = v, true, 0.5f, CancellationToken.None);
        run = false;
    }

    private async UniTask closeView()
    {
        run = true;
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => checkPanel.GetComponent<CanvasGroup>().alpha = v, false, 0.5f, CancellationToken.None);
        checkPanel.SetActive(false);
        run = false;
    }
}
