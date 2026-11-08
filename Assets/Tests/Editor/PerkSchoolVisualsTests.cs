using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;
using UnityEngine;

public class PerkSchoolVisualsTests
{
    [Test]
    public void PerkCardPresentation_ShowsSchoolRarityAndGivenMarks()
    {
        var perk = new NormalPerk("A suspiciously useful test perk", 0, 1f, Color.white, null,
            PerkSchool.Control)
        {
            rarity = Rarity.Epic,
            strengthMultiplier = 1.5f
        };

        PerkCardPresentation presentation = PerkCardPresentation.For(perk, true);

        Assert.That(presentation.School, Is.EqualTo("Control"));
        Assert.That(presentation.Rarity, Is.EqualTo($"EPIC · ×{perk.GetRarityMultiplier()}"));
        Assert.That(presentation.ShowHomeMark, Is.True);
        Assert.That(presentation.ShowLockMark, Is.True);
    }

    [Test]
    public void PerkButton_DecoratesTheVisibleCardWithSchoolRarityAndMarks()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(
            "Assets/Project/Prefabs/UI/Canvas LevelUp.prefab");
        GameObject instance = Object.Instantiate(prefab);
        try
        {
            PerkButton button = instance.transform.Find("Choice 1").GetComponent<PerkButton>();
            var perk = new NormalPerk("A suspiciously useful test perk", 0, 1f, Color.white, null,
                PerkSchool.Control)
            {
                rarity = Rarity.Epic,
                strengthMultiplier = 1.5f
            };

            button.Decorate(perk, null, _ => { }, true);

            Transform schoolTab = button.transform.Find("School tab");
            Assert.That(schoolTab.Find("Name").GetComponent<TMP_Text>().text, Is.EqualTo("Control"));
            Assert.That(button.transform.Find("Rarity").GetComponent<TMP_Text>().text,
                Is.EqualTo($"EPIC · ×{perk.GetRarityMultiplier()}"));
            Assert.That(schoolTab.Find("Home").gameObject.activeSelf, Is.True);
            Assert.That(schoolTab.Find("Lock").gameObject.activeSelf, Is.True);
        }
        finally
        {
            Object.DestroyImmediate(instance);
        }
    }

    [Test]
    public void PerkCardBadges_HaveImportedSprites()
    {
        Assert.That(Resources.Load<Sprite>("PerkCard/house"), Is.Not.Null);
        Assert.That(Resources.Load<Sprite>("PerkCard/padlock"), Is.Not.Null);
    }

    private static IEnumerable<PerkSchool> Schools =>
        System.Enum.GetValues(typeof(PerkSchool)).Cast<PerkSchool>();

    private static float Luminance(Color color)
    {
        Color linear = color.linear;
        return 0.2126f * linear.r + 0.7152f * linear.g + 0.0722f * linear.b;
    }

    private static float Distance(Color a, Color b) =>
        new Vector3(a.r - b.r, a.g - b.g, a.b - b.b).magnitude;

    [Test]
    public void BlackDescriptionIsReadableOnEveryPerkTint()
    {
        foreach (PerkSchool school in Schools)
            for (int variant = 0; variant < PerkSchoolVisuals.VariantCount; variant++)
            {
                float contrastWithBlack = (Luminance(PerkSchoolVisuals.Tint(school, variant)) + 0.05f) / 0.05f;
                Assert.That(contrastWithBlack, Is.GreaterThanOrEqualTo(7f), $"{school} variant {variant}");
            }
    }

    [Test]
    public void TintsOfOneSchoolAreClearlyDifferent()
    {
        foreach (PerkSchool school in Schools)
            for (int variant = 1; variant < PerkSchoolVisuals.VariantCount; variant++)
            {
                float step = Luminance(PerkSchoolVisuals.Tint(school, variant))
                    - Luminance(PerkSchoolVisuals.Tint(school, variant - 1));
                Assert.That(step, Is.GreaterThanOrEqualTo(0.12f), $"{school} variant {variant}");
            }
    }

    [Test]
    public void RareAndEpicStandApartFromEverySchool()
    {
        foreach (PerkSchool school in Schools)
        {
            Color schoolColor = PerkSchoolVisuals.SchoolColor(school);
            Assert.That(Distance(schoolColor, PerkSchoolVisuals.RareColor), Is.GreaterThanOrEqualTo(0.35f), $"{school} vs rare");
            Assert.That(Distance(schoolColor, PerkSchoolVisuals.EpicColor), Is.GreaterThanOrEqualTo(0.35f), $"{school} vs epic");
        }
    }
}
