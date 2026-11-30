using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class IPointerClickable : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private UnityEvent onClick;
    [SerializeField] private UnityEvent onClickLeft;
    [SerializeField] private UnityEvent onClickRight;

    public void OnPointerClick(PointerEventData eventData)
    {
        onClick.Invoke();
        switch (eventData.button)
        {
            case PointerEventData.InputButton.Left:
                onClickLeft.Invoke();
                break;
            case PointerEventData.InputButton.Right:
                onClickRight.Invoke();
                break;
        }
        print($"{transform.name} was clicked!");
    }
}
