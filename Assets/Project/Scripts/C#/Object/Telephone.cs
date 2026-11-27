using Cysharp.Threading.Tasks;
using UnityEngine;

public class Telephone : MonoBehaviour
{
    private Animator _animator;

    private bool requesting = false;
    private Dialogue[] dialogue;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    private void ManageAnimator()
    {
        _animator.SetBool("Calling", requesting);
    }

    public void OnClick()
    {
        if (!requesting) return;

        DialogueManager.Instance.AddToQueue(dialogue);
        requesting = false;

        ManageAnimator();
    }

    public void TryCall(Dialogue[] dialogues)
    {
        if (requesting || DialogueManager.Instance.speaks) return;

        requesting = true;
        this.dialogue = dialogues;

        ManageAnimator();
    }
}
