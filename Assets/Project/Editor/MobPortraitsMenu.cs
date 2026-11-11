using UnityEditor;
using UnityEngine;

public static class MobPortraitsMenu
{
    private const string AssetPath = "Assets/Project/Resources/" + MobPortraits.ResourcePath + ".asset";

    [MenuItem("Space Dibeblos/Rebuild mob portraits")]
    public static void Rebuild()
    {
        MobPortraits asset = AssetDatabase.LoadAssetAtPath<MobPortraits>(AssetPath);
        if (!asset)
        {
            asset = ScriptableObject.CreateInstance<MobPortraits>();
            AssetDatabase.CreateAsset(asset, AssetPath);
        }
        asset.portraits = MobPortraits.FromPrefabs();
        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();
    }
}
