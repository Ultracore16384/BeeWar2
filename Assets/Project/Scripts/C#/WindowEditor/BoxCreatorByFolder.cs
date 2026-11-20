using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoxCreatorByFolder : EditorWindow
{
    private const int TileSize = 32;

    private string _id = "Box";
    private float _Weight = 5f;
    private string _path = "Boxes/box";


    [MenuItem("Tools/Box Creator By Folder")]
    public static void ShowWindow()
    {
        GetWindow<BoxCreatorByFolder>("Box Creator By Folder");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Создание боксов по спрайтам папки", EditorStyles.boldLabel);

        _id = EditorGUILayout.TextField("Основа айди", _id);
        _Weight = EditorGUILayout.FloatField("Вес за тайл", _Weight);
        _path = EditorGUILayout.TextField("Путь к спрайтам", _path);

        EditorGUILayout.Space();

        GUI.enabled = !string.IsNullOrWhiteSpace(_id);
        if (GUILayout.Button("Создать"))
        {
            Sprite[] sprites = Resources.LoadAll<Sprite>(_path);
            for (int i = 0; i < sprites.Length; i++) CreateBox(sprites[i], _Weight, $"{i}{_id}");
        }
        GUI.enabled = true;
    }

    private void CreateBox(Sprite _icon, float _weight, string _iterationName)
    {
        const string folder = "Assets/Resources/Boxes";

        Rect spriteRect = _icon.rect;
        Texture2D tex = _icon.texture;
        int cols = (int)spriteRect.width / TileSize;
        int rows = (int)spriteRect.height / TileSize;

        Rect[,] rects = new Rect[cols, rows]; 
        bool[,] filled = new bool[cols, rows];
        int elementCount = 0;
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                rects[x, y] = new Rect(x * TileSize + (int)spriteRect.x, y * TileSize + (int)spriteRect.y, TileSize, TileSize);
                if (!HasVisiblePixels(tex, rects[x, y])) continue;
                filled[x, y] = true;
                elementCount++;
            }
        }

        MapBox box = ScriptableObject.CreateInstance<MapBox>();
        box.icon = _icon;
        box.mass = _weight * elementCount;

        string name = $"E{elementCount}N{_iterationName}";
        string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{name}.asset");

        Chain[] chains = new Chain[elementCount];
        int i = 0;
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                if (!filled[x, y]) continue;

                Sprite sprite = Sprite.Create(tex, rects[x, y], new Vector2(0.5f, 0.5f), TileSize);
                sprite.name = $"{name}_{x}_{y}";

                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sprite;
                tile.colliderType = Tile.ColliderType.Sprite;

                chains[i] = new Chain(tile, new Vector2Int(x, y));
                i++;
            }
        }

        box.onMap = chains;

        AssetDatabase.CreateAsset(box, path);

        foreach (Chain chain in chains)
        {
            AssetDatabase.AddObjectToAsset(chain.tile.sprite, box);
            AssetDatabase.AddObjectToAsset(chain.tile, box);
        }

        EditorUtility.SetDirty(box);
        AssetDatabase.SaveAssets();

        EditorGUIUtility.PingObject(box);
        Debug.Log($"Создана структура: {path} ({elementCount} тайлов)");
    }

    private static bool HasVisiblePixels(Texture2D tex, Rect cell)
    {
        Color[] pixels = tex.GetPixels((int)cell.x, (int)cell.y, (int)cell.width, (int)cell.height);
        foreach (Color p in pixels)
        {
            if (p.a > 0f) return true;
        }
        return false;
    }
}
