using UnityEngine;

public class Crowbar : MonoBehaviour, IInstrument
{
    private RectTransform _RTMain;

    private void Start()
    {
        _RTMain = GetComponent<RectTransform>();
    }

    public void Do()
    {
        if (Vector2.Distance(_RTMain.position, ViewManager.Instance.itemImg.position) < 300f) ViewManager.Instance.TryBrokeBox();
        print("Crowbar have been used!");
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}
