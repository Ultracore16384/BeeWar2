using System.Collections.Generic;
using UnityEngine;

public class LoadingZone : MonoBehaviour
{
    [SerializeField] private ItemType loadType;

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
        foreach (Box box in load.ToArray()) if (box.data.load != loadType) c++;
        return c;
    }

    public void SetActive(bool active)
    {
        this.active = active;
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!active) return;

        DraggingBox db = collision.GetComponent<DraggingBox>();
        if (!db) return;

        Add(db.Destroy());
    }
}
