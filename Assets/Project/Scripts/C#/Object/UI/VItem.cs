using Project.Libraries.CustomCalculations;
using UnityEngine;
using UnityEngine.UI;

public class VItem : MonoBehaviour
{
    public Item item { get; private set; }

    private string _id;

    public void OnClick()
    {
        if (ViewManager.Instance.areWePickedIt(gameObject)) ViewManager.Instance.TryRemove(gameObject);
        else ViewManager.Instance.TryChoose(gameObject);
    }

    public string GetId()
    {
        return (string)_id.Clone();
    }

    public void Init(Item item, string ID)
    {
        _id = ID;
        RectTransform _RTMain = GetComponent<RectTransform>();
        this.item = item;
        Vector2 factSize = CustomCalculations.needSizeWithSprite(item.icon);
        float zRotationTo = factSize.x > factSize.y ? 90f : 0f;
        _RTMain.localScale = new Vector3(factSize.x, factSize.y, 1f);
        _RTMain.localRotation = Quaternion.Euler(0, 0, zRotationTo);

        GetComponent<Image>().sprite = Services.instancesSerivce.Default(item.icon);
    }
}
