using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class SceneTransition : ISceneTransition
{
    private Dictionary<string, bool> scenesExists = new Dictionary<string, bool>();

    public bool LoadScene(string sceneName)
    {
        if (!scenesExists.ContainsKey(sceneName) || !scenesExists[sceneName]) return false;
        SceneManager.LoadScene(sceneName);
        return true;
    }

    public bool LoadSceneAsync(string sceneName, out AsyncOperation operation)
    {
        operation = null;
        if (!scenesExists.ContainsKey(sceneName) || !scenesExists[sceneName]) return false;
        operation = SceneManager.LoadSceneAsync(sceneName);
        return true;
    }

    public void ExitTheGame()
    {
        Application.Quit();
    }

    public void Init(object[] toInject)
    {
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            scenesExists.Add(Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i)), true);
        }
    }

    public Type[] WhatINeed() => new Type[] { };
    public Type Realizes() => typeof(ISceneTransition);
}
