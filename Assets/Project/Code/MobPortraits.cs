using System;
using System.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public sealed class MobPortraits : ScriptableObject
{
    public const string ResourcePath = "MobPortraits";

    [Serializable]
    public sealed class Portrait
    {
        public string mob;
        public Sprite sprite;
        public Color tint = Color.white;
    }

    public Portrait[] portraits = Array.Empty<Portrait>();

    public static MobPortraits Load() => Resources.Load<MobPortraits>(ResourcePath);

    public Portrait For(string mob) => portraits.FirstOrDefault(value => value.mob == mob);

#if UNITY_EDITOR
    public static Portrait[] FromPrefabs() => AssetDatabase
        .FindAssets("t:Prefab", new[] { "Assets/Project/Prefabs" })
        .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
        .Where(prefab => prefab.TryGetComponent(out Mob mob) && mob.definition)
        .Select(prefab => new Portrait
        {
            mob = prefab.GetComponent<Mob>().definition.displayName,
            sprite = prefab.GetComponent<SpriteRenderer>().sprite,
            tint = prefab.GetComponent<SpriteRenderer>().color
        })
        .OrderBy(portrait => portrait.mob)
        .ToArray();
#endif
}
