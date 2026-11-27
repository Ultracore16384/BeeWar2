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
        ViewManager.Instance.TryBrokeBox();
        print("Crowbar have been used!");
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}
