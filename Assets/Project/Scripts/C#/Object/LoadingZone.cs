using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LoadingZone : MonoBehaviour
{
    [SerializeField] private ItemType loadType;
    [SerializeField] private UnityEvent OnLoadRight;
    [SerializeField] private UnityEvent OnLoadNotRight;

    private bool active;
    private List<Box> load = new List<Box>();

    private void Add(Box box)
    {
        load.Add(box);
    }

    public int Summary()
    {
        return load.Count;
    }

    public int Check()
    {
        int c = 0;
        foreach (Box box in load.ToArray()) if (box.data.load == loadType) c++;
        load = new List<Box>();
        return c;
    }

    public void SetActive(bool active)
    {
        this.active = active;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!active) return;

        if (collision.TryGetComponent<IDragBox>(out IDragBox drag) && drag.TryTake(out Box info))
        {
            Add(info);
            if (loadType == info.data.load) OnLoadRight.Invoke(); 
            else OnLoadNotRight.Invoke();
        }
    }
}
