using UnityEngine;

public class Hammer : MonoBehaviour, IInstrument
{
    private RectTransform _RTMain;

    private void Start()
    {
        _RTMain = GetComponent<RectTransform>();
    }

    public void Do()
    {
        if (Vector2.Distance(_RTMain.position, ViewManager.Instance.itemImg.position) < 300f) ViewManager.Instance.TryBuildBox();
        print("Hammer have been used!");
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}
