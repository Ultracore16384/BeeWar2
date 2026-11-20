using UnityEngine;

public class PerspectiveCanvas : MonoBehaviour
{
    [SerializeField] private float HorizontalViewAngle = 60f;

    public void Invoke()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            RectTransform rectTransform = transform.GetChild(i).GetComponent<RectTransform>();
            float size = 1 / -rectTransform.position.z;
            rectTransform.localScale = new Vector3(size, size, 1);
        }
    }

    private void Update()
    {
        Invoke();
    }
}
