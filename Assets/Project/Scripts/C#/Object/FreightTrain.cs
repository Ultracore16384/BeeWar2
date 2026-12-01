using Project.Libraries.TClamps;
using Project.Libraries.VisualTasks;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class FreightTrain : MonoBehaviour, IClampable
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
        MapBox[] onStart = Services.daysService.anySituationFirstCargoLoadedWith();
        if (onStart != null && onStart.Length > 0) _whereLoadBoxes.AddBoxes(Services.BoxGeneratorService.Generate(onStart, ItemType.Military));
    }

    private Vector2 getPositionWithI(int i)
    {
        return startPos + (shift * (i + 1));
    }

    public async void Next()
    {
        LevelManager.Instance.setReason(("TrainMoves", true));
        await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SILerp(f), setPos: v => transform.position = v, getPositionWithI(_i - 1), getPositionWithI(_i), 0, moveIn, CancellationToken.None);
        List<Box> toAdd = new List<Box>();
        for (int i = 0; i < _cargos[_i].loadTypeCount.Length; i++)
        {
            int count = _cargos[_i].loadTypeCount[i];
            if (count > 0) toAdd.AddRange(Services.BoxGeneratorService.Generate((ItemType)i, _cargos[_i].loadTypeCount[i]));
        }
        _whereLoadBoxes.AddBoxes(toAdd.ToArray());
        _i++;
        LevelManager.Instance.setReason(("TrainMoves", false));
    }

    private void OnValidate()
    {
        if (Clamp()) Debug.LogError($"[FreightTrain] Unacceptable input. Clamping.");
    }

    public bool Clamp()
    {
        return TClamps.ClampFloatMin(ref moveIn, 0f);
    }
}
