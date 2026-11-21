using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VslTasks;

public class DialogueSystem : MonoBehaviour
{
    public static DialogueSystem Instance { get; private set; }

    [SerializeField] private CanvasGroup dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    private List<string> queue = new List<string>();
    private bool speaks = false;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        dialoguePanel.alpha = 0f;
    }

    private async void Speak()
    {
        if (speaks) return;

        speaks = true;

        await Fade(true);
        while(queue.Count > 0)
        {
            string text = queue.Last();
            await VisualTasks.LerpString(f => VisualTasks.Lerp(f), setS: v => dialogueText.text = v, "", text, text.Length / 5f, CancellationToken.None);
            await WaitForSkip();
            queue.RemoveAt(queue.Count - 1);
        }
        await Fade(false);

        speaks = false;
    }

    private async UniTask Fade(bool In)
    {
        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => dialoguePanel.alpha = v, In, 1f, CancellationToken.None);
    }

    private async UniTask WaitForSkip()
    {
        float end = Time.time + 10f;
        while (Time.time < end)
        {
            if (Input.GetMouseButtonDown(0)) break;
            await UniTask.Yield();
        }
    }

    public void AddToQueue(string[] text)
    {
        queue.AddRange(text);
        Speak();
    }
}
