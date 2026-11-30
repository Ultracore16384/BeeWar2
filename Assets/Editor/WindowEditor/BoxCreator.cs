using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

public class BoxCreator : EditorWindow
{
    private const int TileSize = 32;

    private string _ID = "Box";
    private Sprite _icon;
    private float _weight = 1f;


    [MenuItem("Tools/Box Creator")]
    public static void ShowWindow()
    {
        GetWindow<BoxCreator>("Box Creator");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Создание бокса", EditorStyles.boldLabel);

        _ID = EditorGUILayout.TextField("Айди", _ID);
        _weight = EditorGUILayout.FloatField("Вес", _weight);
        _icon = (Sprite)EditorGUILayout.ObjectField("Основной спрайт", _icon, typeof(Sprite), false);

        EditorGUILayout.Space();

        GUI.enabled = !string.IsNullOrWhiteSpace(_ID);
        if (GUILayout.Button("Создать"))
        {
            CreateBox();
        }
        GUI.enabled = true;
    }

    private void CreateBox()
    {
        const string folder = "Assets/Resources/Boxes";

        var box = ScriptableObject.CreateInstance<MapBox>();
        box.icon = _icon;
        box.mass = _weight;

        Rect spriteRect = _icon.rect;
        Texture2D tex = _icon.texture;
        int cols = (int)spriteRect.width / TileSize;
        int rows = (int)spriteRect.height / TileSize;

        List<Chain> chains = new List<Chain>();

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                var cell = new Rect(x * TileSize + (int)spriteRect.x, y * TileSize + (int)spriteRect.y, TileSize, TileSize);

                if (!HasVisiblePixels(tex, cell)) continue;

                Sprite sprite = Sprite.Create(tex, cell, new Vector2(0.5f, 0.5f), TileSize);               
                sprite.name = $"{_ID}_{x}_{y}";

                Tile tile = ScriptableObject.CreateInstance<Tile>();
                tile.sprite = sprite;
                tile.colliderType = Tile.ColliderType.Sprite;

                chains.Add(new Chain(tile, new Vector2Int(x, y)));
            }
        }

        box.onMap = chains.ToArray();

        string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{_ID}.asset");
        AssetDatabase.CreateAsset(box, path);

        foreach (Chain chain in chains)
        {
            AssetDatabase.AddObjectToAsset(chain.tile.sprite, box);
            AssetDatabase.AddObjectToAsset(chain.tile, box);
        }

        EditorUtility.SetDirty(box);
        AssetDatabase.SaveAssets();

        EditorGUIUtility.PingObject(box);
        Debug.Log($"Создана структура: {path} ({chains.Count} тайлов)");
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
