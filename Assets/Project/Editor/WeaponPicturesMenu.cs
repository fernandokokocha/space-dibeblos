using UnityEditor;
using UnityEngine;

public static class WeaponPicturesMenu
{
    private const string AssetPath = "Assets/Project/Resources/" + WeaponPictures.ResourcePath + ".asset";

    [MenuItem("Space Dibeblos/Rebuild weapon pictures")]
    public static void Rebuild()
    {
        WeaponPictures asset = AssetDatabase.LoadAssetAtPath<WeaponPictures>(AssetPath);
        if (!asset)
        {
            asset = ScriptableObject.CreateInstance<WeaponPictures>();
            AssetDatabase.CreateAsset(asset, AssetPath);
        }
        asset.pictures = WeaponPictures.FromPrefabs();
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
    }
}
