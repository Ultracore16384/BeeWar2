using TMPro;
using UnityEngine;

public class EndingManager : MonoBehaviour
{
    [SerializeField] private TMP_Text text;
    [SerializeField] private SpriteRenderer background;

    private void Start()
    {
        Init(Services.endingService.getEnding());
    }

    private void Init(Ending withEnding)
    {
        text.text = withEnding.text;
        background.sprite = withEnding.sprite;
    }

    public void ToMenu()
    {
        Services.daysService.Clear();
        SceneTransitionManager.Instance.TransitionToScene("Menu");
    }
}
