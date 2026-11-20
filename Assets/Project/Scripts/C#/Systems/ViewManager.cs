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

[System.Serializable]
public struct InputInstrumentPrefab
{
    public string type;
    public GameObject prefab;
}

public class ViewManager : MonoBehaviour
{
    public static ViewManager Instance { get; private set; }

    [SerializeField] private InputInstrumentPrefab[] InputInstrumentPrefabs;
    private Dictionary<Type, GameObject> InstrumentPrefabs = new Dictionary<Type, GameObject>();

    [SerializeField] private GameObject ItemPrefab;

    [SerializeField] private GameObject itemsParent;
    [SerializeField] private GameObject instrumentsParent;
    [SerializeField] private GameObject checkPanel;
    [SerializeField] public RectTransform itemImg;
    private Image itemImgImage;

    private Box curBox;

    private int pickedItemId = -1;
    private string instrumentType;
    private IInstrument curIntstrument;
    private bool run = false;

    private void Awake()
    {
        foreach (InputInstrumentPrefab input in InputInstrumentPrefabs) InstrumentPrefabs.Add(Type.GetType(input.type), input.prefab);
        Instance = this;
        print($"ViewManager successfully loaded.");
    }

    private void Start()
    {
        itemImgImage = itemImg.GetComponent<Image>();
    }

    private void Update()
    {
        if (haveInstrument() && Input.GetMouseButtonDown(0)) curIntstrument.Do();
    }

    public bool isBoxBuilded()
    {
        return itemImg.gameObject.activeSelf;
    }

    public bool isActive()
    {
        return checkPanel.activeSelf;
    }

    public bool haveInstrument()
    {
        return curIntstrument != null;
    }

    public bool haveItem()
    {
        return pickedItemId != -1;
    }

    private void InstantiateItem(Item item, Vector3 position)
    {
        VItem created = Instantiate(ItemPrefab, position, Quaternion.identity, itemsParent.transform).GetComponent<VItem>();
        created.Init(item);
    }

    private void InstantiateInstrument(string type)
    {
        curIntstrument = Instantiate(InstrumentPrefabs[Type.GetType(type)], Input.mousePosition, Quaternion.identity, instrumentsParent.transform).GetComponents<MonoBehaviour>().Where(c => c is IInstrument).Cast<IInstrument>().FirstOrDefault();
        instrumentType = type;
    }

    public async void TryView(Box box, Vector2 worldPos)
    {
        if (isActive() || run) return;
        await ViewBox(box, worldPos);
    }

    public async void TryClose()
    {
        if (!isActive() || run || instrumentsParent.transform.childCount > 0 || itemsParent.transform.childCount > 0 || !isBoxBuilded()) return;
        await closeView();
    }

    public bool TryBrokeBox()
    {
        if (!isBoxBuilded()) return false;
        itemImg.gameObject.SetActive(false);
        InstantiateItem(curBox.onMap.boxDown[(int)curBox.data.load].massive[0], itemImg.position);
        InstantiateItem(curBox.onMap.boxUp, itemImg.position);
        return true;
    }

    public bool TryBuildBox()
    {
        if (isBoxBuilded()) return false;
        for (int i = 0; i < itemsParent.transform.childCount; i++)
        {
            Transform child = itemsParent.transform.GetChild(i);
            if (child.tag == "VItem") Destroy(child.gameObject);
        }
        itemImg.gameObject.SetActive(true);
        return true;
    }

    public bool TryChooseInstrument(string type)
    {
        if (haveInstrument() || haveItem()) return false;
        InstantiateInstrument(type);
        return true;
    }

    public bool TryRemoveInstrument(string type)
    {
        if (!haveInstrument() || instrumentType != type) return false;
        curIntstrument.Destroy();
        curIntstrument = null;
        return true;
    }

    public bool TryPickItem(int id)
    {
        if (haveItem() || haveInstrument()) return false;
        pickedItemId = id;
        return true;
    }

    public bool TryRemoveItem(int id)
    {
        if (pickedItemId != id) return false;
        pickedItemId = -1;
        return true;
    }

    private async UniTask ViewBox(Box box, Vector2 worldPos)
    {
        run = true;
        curBox = box;
        checkPanel.SetActive(true);
        itemImgImage.sprite = box.onMap.icon;
        itemImg.position = ScreenMath.worldToCanvas(worldPos);

        Vector2 factSize = CustomCalculations.needSizeWithSprite(box.onMap.icon);
        float zRotationTo = factSize.x > factSize.y ? 90f : 0f;

        VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SLerp(f), setPos: v => itemImg.localScale = v, factSize * 0.01f, factSize * 4f, 1f, 1f, CancellationToken.None);
        VisualTasks.LerpQuaternion(f => VisualTasks.SLerp(f), setQ: v => itemImg.rotation = v, Quaternion.identity, Quaternion.Euler(0, 0, zRotationTo), 1f, CancellationToken.None);
        VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SLerp(f), setPos: v => itemImg.position = v, itemImg.position, new Vector2(Screen.width / 2f, Screen.height / 2f), 0f, 1f, CancellationToken.None);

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
