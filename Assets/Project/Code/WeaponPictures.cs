using System;
using System.Linq;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public sealed class WeaponPictures : ScriptableObject
{
    public const string ResourcePath = "WeaponPictures";

    [Serializable]
    public sealed class Picture
    {
        public string weapon;
        public Sprite sprite;
        public Color tint = Color.white;
    }

    public Picture[] pictures = Array.Empty<Picture>();

    public static WeaponPictures Load() => Resources.Load<WeaponPictures>(ResourcePath);

    public Picture For(string weapon)
    {
        Picture picture = pictures.FirstOrDefault(value => value.weapon == weapon);
        if (picture != null && weapon == Loadout.Binzooka && !picture.sprite)
            return new Picture { weapon = picture.weapon, sprite = BinzookaArt.Sprite, tint = picture.tint };
        return picture;
    }

#if UNITY_EDITOR
    public static Picture[] FromPrefabs() => AssetDatabase
        .FindAssets("t:Prefab", new[] { "Assets/Project/Prefabs" })
        .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
        .Where(prefab => prefab.TryGetComponent(out Weapon weapon) && weapon.bulletPrefab)
        .Select(prefab => new Picture
        {
            weapon = prefab.GetComponent<Weapon>().itemName,
            sprite = prefab.GetComponent<Weapon>().itemName == Loadout.Binzooka
                ? BinzookaArt.Sprite
                : prefab.GetComponent<Weapon>().bulletPrefab.GetComponent<SpriteRenderer>().sprite,
            tint = prefab.GetComponent<Weapon>().bulletPrefab.GetComponent<SpriteRenderer>().color
        })
        .OrderBy(picture => picture.weapon)
        .ToArray();
#endif
}
