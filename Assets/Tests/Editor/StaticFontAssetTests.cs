using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using TMPro;
using UnityEditor;

public class StaticFontAssetTests
{
    private const string MainFontPath =
        "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    private const string FallbackFontPath =
        "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset";

    [Test]
    public void PerkAndUiCharactersAreAvailableWithoutDynamicAtlases()
    {
        TMP_FontAsset main = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(MainFontPath);
        TMP_FontAsset fallback = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FallbackFontPath);

        Assert.That(main, Is.Not.Null);
        Assert.That(fallback, Is.Not.Null);

        Assert.That(main.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Static));
        Assert.That(fallback.atlasPopulationMode, Is.EqualTo(AtlasPopulationMode.Static));
        Assert.That(main.fallbackFontAssetTable, Does.Contain(fallback),
            "The verified static fallback must remain attached to the default game font.");
        Assert.That(main.fallbackFontAssetTable.All(font =>
                font.atlasPopulationMode == AtlasPopulationMode.Static), Is.True,
            "Every fallback attached to the default game font must be static.");

        List<char> missingCharacters = RequiredCharacters()
            .Where(character => !main.HasCharacter(character, true, false))
            .ToList();

        Assert.That(missingCharacters, Is.Empty,
            "Characters missing from the static TextMesh Pro font chain: " +
            string.Join(" ", missingCharacters.Select(character =>
                $"'{character}' (U+{(int)character:X4})")));
    }

    private static IEnumerable<char> RequiredCharacters()
    {
        var characters = new HashSet<char>(Enumerable.Range(32, 95).Select(value => (char)value));
        string[] roots =
        {
            "Assets/Project/Code",
            "Assets/Project/Scenes",
            "Assets/Project/Prefabs",
            "Assets/Project/Resources"
        };
        var extensions = new HashSet<string> { ".cs", ".json", ".prefab", ".unity", ".asset" };

        foreach (string root in roots.Where(Directory.Exists))
        foreach (string path in Directory.GetFiles(root, "*", SearchOption.AllDirectories)
                     .Where(path => extensions.Contains(Path.GetExtension(path))))
        foreach (char character in File.ReadAllText(path).Where(character => character > 127))
            characters.Add(character);

        return characters;
    }
}
