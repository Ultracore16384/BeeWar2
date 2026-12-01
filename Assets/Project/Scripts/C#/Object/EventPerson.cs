using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class EventPerson : MonoBehaviour
{
    private Animator _animator;

    private string _checkFor;
    private bool _gotIt = false;

    private void OnEnable()
    {
        _animator = GetComponent<Animator>();
    }

    public void SetAnimator(int rotate)
    {
        _animator.SetInteger("Rotate", rotate);
    }

    public void Check()
    {
        if (_gotIt) return;

        if (ViewManager.Instance.isItem(out VItem vitem) && vitem.item.name == _checkFor && ViewManager.Instance.TryRemove(out GameObject obj))
        {
            _gotIt = true;
            Destroy(obj);
        }
    }

    public bool Init(string checkFor)
    {
        this._checkFor = checkFor;
        bool old = _gotIt;
        _gotIt = false;
        return old;
    }

    public async UniTask WaitForSuccess(CancellationToken token)
    {
        while (!_gotIt)
        {
            await UniTask.Yield(token);
        }
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}