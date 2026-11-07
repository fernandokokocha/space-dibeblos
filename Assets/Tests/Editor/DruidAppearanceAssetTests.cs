using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class DruidAppearanceAssetTests
{
    private const string AppearancePath = "Assets/Project/Prefabs/Appearance Druid.prefab";
    private const string PickerPath = "Assets/Project/Prefabs/UI/Canvas Pick Hero.prefab";

    [Test]
    public void GameSceneDruidReference_StillTargetsTheGeneratedPrefabRoot()
    {
        GameObject appearance = AssetDatabase.LoadAssetAtPath<GameObject>(AppearancePath);

        Assert.That(appearance, Is.Not.Null);
        Assert.That(AssetDatabase.TryGetGUIDAndLocalFileIdentifier(
            appearance, out string guid, out long localId), Is.True);
        Assert.That(guid, Is.EqualTo("dde182f8acf93ec4fb17cd1848ec712e"));
        Assert.That(localId, Is.EqualTo(3096277343389369540L),
            "Game.unity serializes this local file ID in its Druid prefab reference.");
        Assert.That(appearance.GetComponent<Appearance>(), Is.Not.Null);
        Assert.That(appearance.GetComponent<SpriteRenderer>().color, Is.EqualTo(Color.white));
    }

    [Test]
    public void PickerDruidPortrait_IsUntintedAndUsesTheApprovedSmallerScale()
    {
        GameObject picker = AssetDatabase.LoadAssetAtPath<GameObject>(PickerPath);
        Transform portrait = picker.transform.Find("Panel Class/Button Druid/Pic");
        RawImage image = portrait.GetComponent<RawImage>();

        Assert.That(image.color, Is.EqualTo(Color.white));
        Assert.That(portrait.localScale, Is.EqualTo(Vector3.one));
    }
}
