using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

public class IPointerClickable : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private UnityEvent onClick;

    public void OnPointerClick(PointerEventData eventData)
    {
        onClick.Invoke();
        print($"{transform.name} was clicked!");
    }
}
