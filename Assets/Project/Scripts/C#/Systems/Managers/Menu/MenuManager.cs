using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public void StartNewGame()
    {
        Services.daysService.Clear();
        SceneTransitionManager.Instance.TransitionToScene("Game");
    }

    public void Exit()
    {
        SceneTransitionManager.Instance.ExitTheGame();
    }

    private void Update()
    {
        //

        if (Input.GetMouseButtonDown(1)) SceneTransitionManager.Instance.TransitionToScene("TestAnim");
    }
}
