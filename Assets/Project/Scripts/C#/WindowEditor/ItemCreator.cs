using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class ItemCreator : EditorWindow
{
    private string _id = "NewItem";
    private string _path = "Items/item";


    [MenuItem("Tools/Item Creator By Folder")]
    public static void ShowWindow()
    {
        GetWindow<ItemCreator>("Item Creator By Folder");
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Создание предметов по спрайтам папки", EditorStyles.boldLabel);

        _id = EditorGUILayout.TextField("Основа айди", _id);
        _path = EditorGUILayout.TextField("Путь к спрайтам", _path);

        EditorGUILayout.Space();

        GUI.enabled = !string.IsNullOrWhiteSpace(_id);
        if (GUILayout.Button("Создать"))
        {
            Sprite[] sprites = Resources.LoadAll<Sprite>(_path);
            for (int i = 0; i < sprites.Length; i++) CreateItem(sprites[i], $"{_id}{i}");
        }
        GUI.enabled = true;
    }

    private void CreateItem(Sprite _icon, string _ID)
    {
        const string folder = "Assets/Resources/Items";

        var item = ScriptableObject.CreateInstance<Item>();
        item.icon = _icon;

        string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{_ID}.asset");
        AssetDatabase.CreateAsset(item, path);
        AssetDatabase.AddObjectToAsset(Sprite.Create(_icon.texture, _icon.rect, new Vector2(0.5f, 0.5f), _icon.pixelsPerUnit), item);

        EditorUtility.SetDirty(item);
        AssetDatabase.SaveAssets();

        EditorGUIUtility.PingObject(item);
        Debug.Log($"Создан предмет: {_ID}");
    }
}
