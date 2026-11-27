using Cysharp.Threading.Tasks;
using UnityEngine;

public class EventPerson : MonoBehaviour
{
    private Animator _animator;

    private ItemType _checkFor;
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

        if (ViewManager.Instance.isItem(out VItem vitem) && vitem.item.type == _checkFor && ViewManager.Instance.TryRemove(out GameObject obj))
        {
            _gotIt = true;
            Destroy(obj);
        }
    }

    public void Init(ItemType checkFor)
    {
        this._checkFor = checkFor;
    }

    public async UniTask WaitForSuccess()
    {
        while (!_gotIt)
        {
            await UniTask.Yield();
        }
    }

    public void Destroy()
    {
        Destroy(gameObject);
    }
}