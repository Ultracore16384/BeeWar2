using CustCalculations;
using UnityEngine;
using UnityEngine.UI;

public class VItem : MonoBehaviour
{
    public Item item { get; private set; }

    private RectTransform _RTMain;
    private UIMouseFollower _FollowerMain;

    private bool _choosen = false;
    private string _id;

    private void Update()
    {
        _FollowerMain.enabled = _choosen;
    }

    public void OnClick()
    {
        if (_choosen ? ViewManager.Instance.TryRemove(gameObject) : ViewManager.Instance.TryChoose(gameObject)) _choosen = !_choosen;
    }

    public string GetId()
    {
        return (string)_id.Clone();
    }

    public void Init(Item item, string ID)
    {
        _id = ID;
        _RTMain = GetComponent<RectTransform>();
        _FollowerMain = GetComponent<UIMouseFollower>();
        this.item = item;
        Vector2 factSize = CustomCalculations.needSizeWithSprite(item.icon);
        float zRotationTo = factSize.x > factSize.y ? 90f : 0f;
        _RTMain.localScale = new Vector3(factSize.x, factSize.y, 1f);
        _RTMain.localRotation = Quaternion.Euler(0, 0, zRotationTo);

        GetComponent<Image>().sprite = item.icon;
    }
}
