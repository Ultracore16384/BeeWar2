using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using VslTasks;

public class FreightTrain : MonoBehaviour
{
    [SerializeField] private GameObject cargo;
    [SerializeField] private Vector2 shift;
    [SerializeField] private float moveIn = 3f;

    [SerializeField] private Vector2 startPos;

    private BoxGrid _whereLoadBoxes;
    private Cargo[] _cargos;
    private int _i = 0;

    private void Awake()
    {
        startPos = transform.position;
    }

    public void Init(Cargo[] cargos, BoxGrid whereLoadBoxes)
    {
        _whereLoadBoxes = whereLoadBoxes;
        _cargos = cargos;
        Vector2 pos = -shift;
        for (int i = 0; i < cargos.Length; i++)
        {
            Instantiate(cargo, transform.position + (Vector3)pos, Quaternion.identity, transform);
            pos -= shift;
        }
    }

    private Vector2 getPositionWithI(int i)
    {
        return startPos + (shift * (i + 1));
    }

    public async void Next()
    {
        await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SILerp(f), setPos: v => transform.position = v, getPositionWithI(_i - 1), getPositionWithI(_i), 0, moveIn, CancellationToken.None);
        List<Box> toAdd = new List<Box>();
        for (int i = 0; i < _cargos[_i].loadTypeCount.Length; i++)
        {
            toAdd.AddRange(BoxGenerator.Generate((ItemType)i, _cargos[_i].loadTypeCount[i]));
        }
        _whereLoadBoxes.AddBoxes(toAdd.ToArray());
        _i++;
    }
}
