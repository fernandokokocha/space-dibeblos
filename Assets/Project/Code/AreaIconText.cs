using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Adds an inline Area sprite while leaving room for it in TMP's own wrapping/layout.</summary>
public sealed class AreaIconText : MonoBehaviour
{
    private const string Marker = " <color=#00000000>00</color>";
    private static readonly Color IconColor = new Color32(20, 126, 148, 255);

    private TMP_Text text;
    private Image icon;

    public static void Apply(TMP_Text target, bool visible)
    {
        if (!target) return;
        target.text = target.text.Replace(Marker, string.Empty);
        AreaIconText presenter = target.GetComponent<AreaIconText>();
        if (!presenter) presenter = target.gameObject.AddComponent<AreaIconText>();
        presenter.EnsureParts(target);
        presenter.icon.gameObject.SetActive(visible);
        if (!visible) return;
        target.text += Marker;
        presenter.Refresh();
    }

    public void Refresh()
    {
        if (!text || !icon || !icon.gameObject.activeSelf) return;
        text.ForceMeshUpdate(true, true);
        TMP_TextInfo info = text.textInfo;
        if (info == null || info.characterCount == 0) return;

        TMP_CharacterInfo marker = info.characterInfo[info.characterCount - 1];
        float size = Mathf.Max(12f, text.fontSize * .9f);
        RectTransform rect = icon.rectTransform;
        rect.sizeDelta = Vector2.one * size;
        rect.anchoredPosition = new Vector2(
            (marker.bottomLeft.x + marker.topRight.x) * .5f,
            (marker.bottomLeft.y + marker.topRight.y) * .5f);
    }

    private void LateUpdate() => Refresh();

    private void EnsureParts(TMP_Text target)
    {
        text = target;
        Transform existing = target.transform.Find("Area icon");
        if (existing) icon = existing.GetComponent<Image>();
        if (!icon)
        {
            GameObject iconObject = new GameObject("Area icon", typeof(RectTransform), typeof(Image));
            iconObject.layer = target.gameObject.layer;
            iconObject.transform.SetParent(target.transform, false);
            icon = iconObject.GetComponent<Image>();
            icon.sprite = Resources.Load<Sprite>("UI/area");
            icon.color = IconColor;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            RectTransform rect = icon.rectTransform;
            rect.anchorMin = rect.anchorMax = target.rectTransform.pivot;
            rect.pivot = Vector2.one * .5f;
        }
    }
}
