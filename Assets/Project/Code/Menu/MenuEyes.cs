using UnityEngine;
using UnityEngine.UI;

public sealed class MenuEyes : MonoBehaviour
{
    public static MenuEyes Create(Transform canvas)
    {
        GameObject root = new GameObject("Solbebid eyes", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        root.layer = 5;
        root.transform.SetParent(canvas, false);
        root.transform.SetAsFirstSibling();
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.43f, .12f);
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(168f, 74f);

        Image image = root.GetComponent<Image>();
        image.sprite = Resources.Load<Sprite>("Menu/solbebid-eyes");
        image.color = new Color(1f, 1f, 1f, .60f);
        image.preserveAspect = true;
        image.raycastTarget = false;

        return root.AddComponent<MenuEyes>();
    }
}
