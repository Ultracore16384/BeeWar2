using UnityEngine;

public class Telephone : MonoBehaviour
{
    private bool requesting = false;
    private string[] text;

    public void OnClick()
    {
        if (!requesting) return;

        DialogueSystem.Instance.AddToQueue(text);
        requesting = false;

        //
        GetComponent<SpriteRenderer>().color = Color.white;
    }

    public void TryCall(string[] text)
    {
        requesting = true;
        this.text = text;

        //
        GetComponent<SpriteRenderer>().color = Color.red;
    }
}
