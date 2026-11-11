using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestWindowTests
{
    private static readonly string LongestItem =
        Loadout.UnlockableItems.OrderByDescending(item => item.Length).First();

    [Test]
    public void UnlockNamesTheItemAndFitsTheLongestName()
    {
        AssertFits(parent => ChestRewards.Unlocked(parent, LongestItem, () => { }),
            LongestItem + " unlocked!");
    }

    [Test]
    public void ItemUnlockShowsItsKindAndHeroPickerDescription()
    {
        AssertUnlockDetails(Loadout.GreedyWig, "Item", CatalogData.ItemDescription(Loadout.GreedyWig));
    }

    [Test]
    public void WeaponUnlockShowsItsKindAndCatalogDescription()
    {
        AssertUnlockDetails(Loadout.PlasmaGrenade, "Weapon",
            CatalogData.WeaponDescription(Loadout.PlasmaGrenade));
    }

    [Test]
    public void EveryUnlockableFitsWithItsRealNameAndDescription()
    {
        foreach (string item in Loadout.UnlockableItems)
        {
            string description = CatalogData.UnlockDescription(item);
            Assert.That(description, Is.Not.Empty, item);
            AssertUnlockDetails(item, CatalogData.UnlockKind(item), description);
            AssertFits(parent => ChestRewards.Unlocked(parent, item, () => { }), item + " unlocked!");
        }
    }

    [TestCase(Loadout.Laser)]
    [TestCase(Loadout.PlotArmor)]
    public void UnlockShowsThePictureOfWhatWasUnlocked(string item)
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            RectTransform window = ChestRewards.Unlocked(canvas.transform, item, () => { });
            Image picture = window.Find($"Body/Unlock/Model box/{item}").GetComponent<Image>();
            WeaponPictures.Picture weapon = WeaponPictures.Load().For(item);
            Sprite expected = weapon != null ? weapon.sprite : Resources.Load<Sprite>(Loadout.PassiveIcon(item));
            Assert.That(expected, Is.Not.Null);
            Assert.That(picture.sprite, Is.EqualTo(expected));
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }

    [Test]
    public void ShrugShowsNoPicture()
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            Assert.That(ChestRewards.Shrug(canvas.transform, () => { }).Find("Body/Picture row"), Is.Null);
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }

    [Test]
    public void ShrugGivesCurrencyAndFits()
    {
        AssertFits(parent => ChestRewards.Shrug(parent, () => { }), "+1 currency");
    }

    private static void AssertUnlockDetails(string item, string kind, string description)
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            RectTransform window = ChestRewards.Unlocked(canvas.transform, item, () => { });
            Assert.That(window.Find("Body/Unlock/Details/Kind").GetComponent<TMP_Text>().text,
                Is.EqualTo(kind));
            Assert.That(window.Find("Body/Unlock/Details/Description").GetComponent<TMP_Text>().text,
                Is.EqualTo(description));
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }

    private static void AssertFits(System.Func<Transform, RectTransform> show, string message)
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            ((RectTransform)canvas.transform).sizeDelta = new Vector2(800f, 600f);
            RectTransform window = show(canvas.transform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(window);
            Canvas.ForceUpdateCanvases();

            Assert.That(window.GetComponentsInChildren<TMP_Text>()
                .Single(text => text.name == "Message").text, Does.StartWith(message));
            Assert.That(window.Find("Body/Buttons/Button OK, weird box"), Is.Not.Null);
            Rect inside = window.rect;
            foreach (TMP_Text text in window.GetComponentsInChildren<TMP_Text>())
            {
                text.ForceMeshUpdate(true, true);
                string context = $"{text.name} = {text.text}";
                Assert.That(text.isTextOverflowing, Is.False, context);
                Assert.That(text.isTextTruncated, Is.False, context);
                Bounds bounds = text.textBounds;
                Vector3 min = window.InverseTransformPoint(text.transform.TransformPoint(bounds.min));
                Vector3 max = window.InverseTransformPoint(text.transform.TransformPoint(bounds.max));
                Assert.That(inside.Contains(min) && inside.Contains(max), Is.True, context);
            }
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }
}
