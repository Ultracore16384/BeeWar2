using Cysharp.Threading.Tasks;
using ScrMath;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using UnityEngine.Tilemaps;
using VslTasks;

public class BoxData
{
    public string letter { get; private set; }
    public ItemType load { get; private set; }

    public BoxData(string letter, ItemType load)
    {
        this.letter = letter;
        this.load = load;
    }

    public BoxData Copy()
    {
        return new BoxData(letter, load);
    }
}

public class BoxPosition
{
    private Vector2Int _position;
    private Vector2Int[] _chainPositions;

    public Vector2Int pos => _position;
    public Vector2Int[] chainPoses => _chainPositions.ToArray();

    public void SetPos(Vector2Int position)
    {
        Vector2Int translate = position - _position;
        for (int i = 0; i < _chainPositions.Length; i++) _chainPositions[i] += translate;
        _position = position;
    }

    public BoxPosition(MapBox mapBox, Vector2Int position)
    {
        _position = Vector2Int.zero;
        _chainPositions = new Vector2Int[mapBox.onMap.Length];
        for (int i = 0; i < _chainPositions.Length; i++) _chainPositions[i] = mapBox.onMap[i].shift;
        SetPos(position);
    }
}

public class Box
{
    public MapBox onMap { get; private set; }
    public BoxData data { get; private set; }

    public Box(MapBox mb, BoxData data)
    {
        this.onMap = mb;
        this.data = data;
    }

    public Box Copy()
    {
        return new Box(onMap, data.Copy());
    }
}

public class StructGrid
{
    private Tilemap boxes;

    private readonly RectInt rect;
    private readonly Dictionary<Vector2Int, int> map = new Dictionary<Vector2Int, int>();
    private readonly Dictionary<int, Box> boxesPull = new Dictionary<int, Box>();
    private readonly Dictionary<int, BoxPosition> boxesPosPull = new Dictionary<int, BoxPosition>();

    private int i = 0;

    public bool IsExists(Vector2 pos)
    {
        return IsExists(WorldToMap(pos));
    }

    public bool IsExists(Vector2Int pos)
    {
        return map.ContainsKey(pos);
    }

    public bool IsHereABox(Vector2Int pos)
    {
        return IsExists(pos) && map[WorldToMap(pos)] != -1;
    }

    public bool IsHereABox(Vector2 pos)
    {
        return IsHereABox(WorldToMap(pos));
    }

    public bool CanBeHere(MapBox box, Vector2 pos)
    {
        foreach (Vector2Int c in new BoxPosition(box, WorldToMap(pos)).chainPoses) if (!IsExists(c) || (IsExists(c) && GetID(c) != -1)) return false;
        return true;
    }

    public void AddToMap(int id)
    {
        foreach (Vector2Int c in boxesPosPull[id].chainPoses) map[c] = id;
        Draw(id);
    }

    public void RemoveFromMap(int id)
    {
        foreach (Vector2Int c in boxesPosPull[id].chainPoses) map[c] = -1;
        Erase(id);
    }

    public void Draw(int id)
    {
        MapBox mb = boxesPull[id].onMap;
        BoxPosition bp = boxesPosPull[id];
        for (int i = 0; i < mb.onMap.Length; i++) boxes.SetTile((Vector3Int)bp.chainPoses[i], mb.onMap[i].tile);
    }

    public void Erase(int id)
    {
        MapBox mb = boxesPull[id].onMap;
        BoxPosition bp = boxesPosPull[id];
        for (int i = 0; i < mb.onMap.Length; i++) boxes.SetTile((Vector3Int)bp.chainPoses[i], null);
    }

    public int GetID(Vector2 pos)
    {
        return GetID(WorldToMap(pos));
    }

    public int GetID(Vector2Int pos)
    {
        return map[pos];
    }

    public Box GetBoxCopy(Vector2 pos)
    {
        return GetBoxCopy(WorldToMap(pos));
    }

    public Box GetBoxCopy(Vector2Int pos)
    {
        return GetBoxCopy(GetID(pos));
    }

    public Box GetBoxCopy(int id)
    {
        return boxesPull[id].Copy();
    }

    public MapBox GetScriptable(int id)
    {
        return boxesPull[id].onMap;
    }

    public Vector2 GetPos(int id)
    {
        return MapToWorld(boxesPosPull[id].pos);
    }

    private Vector2Int FindPosForBox(MapBox mb)
    {
        Vector2Int shift = rect.min;
        for (int y = 0; y < rect.height; y++)
        {
            for (int x = 0; x < rect.width; x++)
            {
                Vector2Int pos = shift + new Vector2Int(x, y);
                if (CanBeHere(mb, pos)) return pos;
            }
        }
        return new Vector2Int(0, 0);
    }

    private void AddBox(Box box, BoxPosition pos)
    {
        boxesPull.Add(i, box);
        boxesPosPull.Add(i, pos);
        AddToMap(i);
        i++;
    }

    public void AddBoxes(Box[] toAdd)
    {
        List<Box> list = toAdd.ToList();
        list.Sort((a, b) => a.onMap.onMap.Length.CompareTo(b.onMap.onMap.Length));
        list.Reverse();
        Box[] arr = list.ToArray();

        Vector2Int shift = rect.min;
        for (int i = 0; i < arr.Length; i++) AddBox(new Box(arr[i].onMap, arr[i].data), new BoxPosition(arr[i].onMap, FindPosForBox(arr[i].onMap)));
    }

    public void TranslateBox(int id, Vector2 pos)
    {
        TranslateBox(id, WorldToMap(pos));
    }

    public void TranslateBox(int id, Vector2Int pos)
    {
        boxesPosPull[id].SetPos(pos);
        AddToMap(id);
    }

    public Vector2Int WorldToMap(Vector2 world)
    {
        return (Vector2Int)boxes.WorldToCell(world);
    }

    public Vector2 MapToWorld(Vector2Int map)
    {
        return boxes.CellToWorld((Vector3Int)map);
    }

    public StructGrid(Tilemap grid, Vector2Int[] positions)
    {
        boxes = grid;

        Vector2Int min = positions[0];
        Vector2Int max = positions[0];

        foreach (Vector2Int pos in positions)
        {
            min = Vector2Int.Min(min, pos);
            max = Vector2Int.Max(max, pos);
            map.Add(pos, -1);
        }
        rect = new RectInt(min, max - min);

        MonoBehaviour.print($"StructGrid successfully initialized with {map.Keys.Count} possible positions.");
    }
}

public class BoxGrid : MonoBehaviour
{
    [SerializeField] private GameObject draggingBoxPrefab;
    [SerializeField] private Tilemap floor;
    [SerializeField] private Tilemap boxes;

    private StructGrid _structGrid;
    private bool _dragging = false;

    private void Awake()
    {
        List<Vector2Int> possiblePositions = new List<Vector2Int>();
        foreach (Vector2Int pos in floor.cellBounds.allPositionsWithin) if (floor.HasTile((Vector3Int)pos)) possiblePositions.Add(pos);
        _structGrid = new StructGrid(boxes, possiblePositions.ToArray());
    }

    private void Update()
    {
        Vector2Int pos = _structGrid.WorldToMap(ScreenMath.worldMousePos());
        if (_structGrid.IsExists(pos) && _structGrid.GetID(pos) != -1)
        {
            if (Input.GetMouseButtonDown(0)) dragBox(_structGrid.GetID(pos));
            else if (Input.GetMouseButtonDown(1))
            {
                if (ViewManager.Instance.TryView(_structGrid.GetBoxCopy(pos), _structGrid.MapToWorld(pos), this, pos)) _structGrid.RemoveFromMap(_structGrid.GetID(pos));
            }
        }
    }

    private async void dragBox(int mapID)
    {
        if (_dragging) return;
        _dragging = true;
        try
        {
            await dragBoxTask(mapID);
        }
        catch (Exception ex)
        {
            //Debug.LogError(ex.ToString());
        }
        _dragging = false;
    }

    private async UniTask dragBoxTask(int mapID)
    {
        _structGrid.RemoveFromMap(mapID);

        Box box = _structGrid.GetBoxCopy(mapID);
        DraggingBox Drag = Instantiate(draggingBoxPrefab, _structGrid.GetPos(mapID), Quaternion.identity).GetComponent<DraggingBox>();
        Drag.Init(box);
        CancellationToken token = Drag.gameObject.GetCancellationTokenOnDestroy();
        await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SLerp(f), setPos: v => Drag.transform.localScale = v, new Vector2(1f, 1f), new Vector2(1.2f, 1.2f), 1f, 0.5f, Drag.gameObject.GetCancellationTokenOnDestroy());

        await UniTask.Yield(token);
        while (!Input.GetMouseButtonDown(0))
        {
            Vector2 worldMousePos = ScreenMath.worldMousePos();
            Vector2 pos = Drag.transform.position;
            Drag.AddForce(Vector2.Normalize(worldMousePos - pos));

            await UniTask.Yield(token);
        }

        await VisualTasks.LerpVector2ToVector2WithZ(f => VisualTasks.SLerp(f), setPos: v => Drag.transform.localScale = v, new Vector2(1.2f, 1.2f), new Vector2(1f, 1f), 1f, 0.5f, Drag.gameObject.GetCancellationTokenOnDestroy());
        if (_structGrid.CanBeHere(box.onMap, Drag.transform.position)) _structGrid.TranslateBox(mapID, Drag.transform.position);
        else _structGrid.AddToMap(mapID);
        Destroy(Drag.gameObject);
    }

    public bool Contains(Vector2Int on)
    {
        return _structGrid.IsHereABox(on);
    }

    public bool Contains(Vector2 on)
    {
        return _structGrid.IsHereABox(on);
    }

    public void AddBoxes(Box[] toAdd)
    {
        _structGrid.AddBoxes(toAdd);
    }
}
