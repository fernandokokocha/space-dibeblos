using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class ShrineBanner : MonoBehaviour
{
    private TMP_Text label;
    private Image face;

    public TMP_Text Label => label;

    public static ShrineBanner Create(Transform parent, string name)
    {
        GameObject root = new GameObject(name, typeof(RectTransform));
        root.layer = 5;
        root.transform.SetParent(parent, false);
        LayoutElement size = root.AddComponent<LayoutElement>();
        size.minHeight = size.preferredHeight = UiBlocks.HeaderHeight;

        ShrineBanner banner = root.AddComponent<ShrineBanner>();
        banner.label = UiBlocks.Banner(root.transform, string.Empty, UiPalette.Paper);
        banner.face = banner.label.transform.parent.GetComponent<Image>();
        banner.StretchFace();
        return banner;
    }

    public void SetFrame(Vector2 anchor, Vector2 pivot, Vector2 position, float width)
    {
        RectTransform rect = (RectTransform)transform;
        rect.anchorMin = rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(width, UiBlocks.HeaderHeight);
    }

    public void Show(ShrineType type, string detail = null)
    {
        label.text = ShrineSettings.BannerName(type) +
            (string.IsNullOrEmpty(detail) ? string.Empty : "  " + detail);
        face.color = ShrineArt.ColorFor(type);
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);

    private void StretchFace()
    {
        RectTransform rect = (RectTransform)face.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }
}
