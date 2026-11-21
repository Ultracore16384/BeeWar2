using CustCalculations;
using UnityEngine;
using UnityEngine.UI;
using VslTasks;

public class InstrumentHolder : MonoBehaviour
{
    [SerializeField] private Sprite instrumentIcon;
    [SerializeField] private string instrumentType;

    [SerializeField] private Image _ImageInstrumentIcon;
    [SerializeField] private Image _ImageMain; 

    private bool _have = true;

    public string ID => instrumentType;

    private void Start()
    {
        Vector3 localScale = CustomCalculations.needSizeWithSprite(instrumentIcon) / 4f;
        localScale.z = 1f;
        _ImageInstrumentIcon.GetComponent<RectTransform>().localScale = localScale;
        InstrumentBack();
    }

    private async void InstrumentBack()
    {
        _have = true;
        _ImageInstrumentIcon.sprite = instrumentIcon;
        _ImageInstrumentIcon.color = new Color(1f, 1f, 1f, 1f);
        await VisualTasks.LerpColorAlpha(f => VisualTasks.SLerp(f), v => _ImageMain.color = v, _ImageMain.color, 0f, 0f, 0.5f, System.Threading.CancellationToken.None);
    }

    private async void InstrumentRemove()
    {
        _have = false;
        _ImageInstrumentIcon.color = new Color(1f, 1f, 1f, 0f);
        _ImageInstrumentIcon.sprite = null;
        await VisualTasks.LerpColorAlpha(f => VisualTasks.SLerp(f), v => _ImageMain.color = v, _ImageMain.color, 0f, 0f, 0.5f, System.Threading.CancellationToken.None);
    }

    public void OnClick()
    {
        if (_have)
        {
            //if (ViewManager.Instance.TryChooseInstrument(instrumentType)) InstrumentRemove();
        }
        else
        {
            //if (ViewManager.Instance.TryRemoveInstrument(instrumentType)) InstrumentBack();
        }
    }
}
