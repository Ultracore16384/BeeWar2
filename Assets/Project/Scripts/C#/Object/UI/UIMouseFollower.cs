using Project.Libraries.CustomCalculations;
using UnityEngine;

public class UIMouseFollower : MonoBehaviour
{
    private RectTransform _RTMain;

    private Quaternion _targetRotation;
    private Vector2 _velocity;

    private void Start()
    {
        _RTMain = GetComponent<RectTransform>();
    }

    private void Update()
    {
        _targetRotation = Quaternion.Euler(0, 0, _targetRotation.eulerAngles.z + (Input.mouseScrollDelta.y * 20f));
        _RTMain.position = Vector2.SmoothDamp(_RTMain.position, Input.mousePosition, ref _velocity, 0.5f);
        _RTMain.rotation = Quaternion.Lerp(_RTMain.rotation, _targetRotation, 0.2f);
    }
}
