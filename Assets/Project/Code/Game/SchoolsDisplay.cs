using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class SchoolsDisplay : MonoBehaviour
{
    private static readonly Color Night = new Color32(18, 22, 40, 255);
    private static readonly Color Line = new Color32(23, 17, 38, 255);
    private SchoolCommitments commitments;
    private RectTransform chips;

    public IReadOnlyList<PerkSchool> DisplayedSchools => commitments.Schools;

    public static SchoolsDisplay Create(Transform parent, SchoolCommitments commitments)
    {
        GameObject root = Rect("Current schools", parent);
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.anchorMin = rootRect.anchorMax = new Vector2(0f, 1f);
        rootRect.pivot = new Vector2(0f, 1f);
        rootRect.anchoredPosition = new Vector2(15f, -15f);
        rootRect.sizeDelta = new Vector2(305f, 54f);
        root.AddComponent<Image>().color = Night;
        AddOutline(root, 3f);

        TMP_Text label = Text("SCHOOLS", root.transform, 13f, Color.white);
        RectTransform labelRect = label.rectTransform;
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = new Vector2(0f, 1f);
        labelRect.pivot = new Vector2(0f, .5f);
        labelRect.anchoredPosition = new Vector2(10f, 0f);
        labelRect.sizeDelta = new Vector2(68f, 48f);

        GameObject chipRow = Rect("School chips", root.transform);
        SchoolsDisplay view = root.AddComponent<SchoolsDisplay>();
        view.chips = chipRow.GetComponent<RectTransform>();
        view.chips.anchorMin = new Vector2(0f, 0f);
        view.chips.anchorMax = Vector2.one;
        view.chips.offsetMin = new Vector2(78f, 7f);
        view.chips.offsetMax = new Vector2(-7f, -7f);
        HorizontalLayoutGroup layout = chipRow.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 5f;
        layout.childAlignment = TextAnchor.MiddleLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
        view.Bind(commitments);
        return view;
    }

    public void Bind(SchoolCommitments value)
    {
        if (commitments != null) commitments.Changed -= Render;
        commitments = value;
        commitments.Changed += Render;
        Render();
    }

    private void OnDestroy()
    {
        if (commitments != null) commitments.Changed -= Render;
    }

    private void Render()
    {
        for (int i = chips.childCount - 1; i >= 0; i--)
        {
            GameObject child = chips.GetChild(i).gameObject;
            if (Application.isPlaying) Destroy(child);
            else DestroyImmediate(child);
        }

        foreach (PerkSchool school in commitments.Schools)
        {
            GameObject chip = Rect(school.ToString(), chips);
            chip.AddComponent<Image>().color = PerkSchoolVisuals.SchoolColor(school);
            AddOutline(chip, 2f);
            TMP_Text text = Text(school.ToString().ToUpperInvariant(), chip.transform, 12f,
                SchoolTextColor(school));
            Stretch(text.rectTransform, 4f);
        }
        Canvas.ForceUpdateCanvases();
    }

    private static Color SchoolTextColor(PerkSchool school) =>
        school == PerkSchool.Precision || school == PerkSchool.Greed
            ? PerkSchoolVisuals.Ink
            : Color.white;

    private static TMP_Text Text(string value, Transform parent, float size, Color color)
    {
        GameObject result = Rect(value, parent);
        TMP_Text text = result.AddComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.enableWordWrapping = false;
        text.enableAutoSizing = false;
        text.overflowMode = TextOverflowModes.Overflow;
        text.raycastTarget = false;
        return text;
    }

    private static GameObject Rect(string name, Transform parent)
    {
        GameObject result = new GameObject(name, typeof(RectTransform));
        result.layer = 5;
        result.transform.SetParent(parent, false);
        return result;
    }

    private static void Stretch(RectTransform rect, float inset)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.one * inset;
        rect.offsetMax = -Vector2.one * inset;
    }

    private static void AddOutline(GameObject target, float width)
    {
        Outline outline = target.AddComponent<Outline>();
        outline.effectColor = Line;
        outline.effectDistance = new Vector2(width, -width);
        outline.useGraphicAlpha = false;
    }
}

public sealed class CurrentSchools : MonoBehaviour
{
    public SchoolCommitments Commitments { get; private set; }

    public IReadOnlyList<PerkSchool> Schools => Commitments == null
        ? (IReadOnlyList<PerkSchool>)new PerkSchool[0]
        : Commitments.Schools;

    public void Initialize(SchoolCommitments commitments) => Commitments = commitments;
}
