using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Project.Libraries.VisualTasks;
using Project.Libraries.TClamps;
using System;
using UnityEngine.UI;

public struct Dialogue
{
    public string[] text { get; private set; }
    public CancellationToken toEnd { get; private set; }

    public Dialogue(string[] text, CancellationTokenSource ctsource)
    {
        this.text = text;
        this.toEnd = ctsource != null? ctsource.Token : CancellationToken.None;
    }
}

public class DialogueManager : MonoBehaviour, IClampable
{
    public static DialogueManager Instance { get; private set; }

    [SerializeField] private float fadeT = 0.5f;
    [SerializeField] private float WaitForSkipMax = 10f;
    [SerializeField] private float speed = 10f;
    [SerializeField] private CanvasGroup dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;

    private Action pressed;
    private List<Dialogue> queue = new List<Dialogue>();
    private bool _speaks = false;
    public bool speaks => _speaks;

    private void OnValidate()
    {
        if (Clamp()) Debug.LogError("[DialogueSystem] Unnacceptable input. Clamping.");
    }

    public bool Clamp()
    {
        bool[] Try = new bool[] { TClamps.ClampFloatMin(ref fadeT, 0f), TClamps.ClampFloatMin(ref WaitForSkipMax, 0f), TClamps.ClampFloatMin(ref speed, 0f) };
        return Try.Any(b => b);
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        dialoguePanel.alpha = 0f;
    }

    private async UniTask Speak()
    {
        if (_speaks || queue.Count == 0) return;

        _speaks = true;
        //Conflicts with the next turn awaiting!!!
        //LevelManager.Instance.SetReason("Dialogue", true);

        dialogueText.text = "";
        Dialogue toSpeak = queue.First();
        queue.RemoveAt(0);

        await Fade(true);
        for (int i = 0; i < toSpeak.text.Length; i++)
        {
            string text = toSpeak.text[i];
            await VisualTasks.LerpString(f => VisualTasks.Lerp(f), setS: v => dialogueText.text = v, "", text, text.Length / speed, CancellationToken.None);

            if (i < toSpeak.text.Length - 1) await WaitForSkip();
        }
        dialoguePanel.blocksRaycasts = false;
        await toSpeak.toEnd.WaitUntilCanceled();
        await Fade(false);

        _speaks = false;
        //LevelManager.Instance.SetReason("Dialogue", false);

        _ = Speak();
    }

    private async UniTask Fade(bool In)
    {
        dialoguePanel.blocksRaycasts = In;

        if (In) dialoguePanel.gameObject.SetActive(true);

        await VisualTasks.LerpAlpha(f => VisualTasks.SLerp(f), setValue: v => dialoguePanel.alpha = v, In, fadeT, CancellationToken.None);
        
        if (!In) dialoguePanel.gameObject.SetActive(false);
    }

    private async UniTask WaitForSkip()
    {
        CancellationTokenSource clicked = new CancellationTokenSource();
        pressed += clicked.Cancel;

        await UniTask.WhenAny(UniTask.WaitUntilCanceled(clicked.Token), UniTask.WaitForSeconds(WaitForSkipMax));

        pressed -= clicked.Cancel;
        clicked.Dispose();
    }

    public void AddToQueue(Dialogue[] toAdd)
    {
        queue.AddRange(toAdd);
        _ = Speak();
    }

    public void AddToQueuePersistent(Dialogue[] toAdd)
    {
        List<Dialogue> temp = new List<Dialogue>();
        temp.AddRange(toAdd);
        temp.AddRange(queue);
        queue = temp;
        _ = Speak();
    }

    public void Click()
    {
        if (pressed != null) pressed.Invoke();
    }
}
