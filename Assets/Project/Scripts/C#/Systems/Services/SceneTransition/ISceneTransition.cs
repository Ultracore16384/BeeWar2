using UnityEngine;

public interface ISceneTransition : IService
{
    public bool LoadScene(string sceneName);
    public bool LoadSceneAsync(string sceneName, out AsyncOperation operation);
    public void ExitTheGame();
}
