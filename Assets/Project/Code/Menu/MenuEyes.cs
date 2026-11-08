using UnityEngine;
using UnityEngine.UI;

public sealed class MenuEyes : MonoBehaviour
{
    private static readonly Vector2 RestPosition = new Vector2(135f, 88f);
    private RectTransform rect;
    private Vector2 velocity;

    public static MenuEyes Create(Transform canvas)
    {
        GameObject root = new GameObject("Solbebid eyes", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(Image));
        root.layer = 5;
        root.transform.SetParent(canvas, false);
        root.transform.SetAsFirstSibling();
        RectTransform rect = root.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(.68f, .66f);
        rect.pivot = new Vector2(.5f, .5f);
        rect.anchoredPosition = RestPosition;
        rect.sizeDelta = new Vector2(205f, 90f);

        Image image = root.GetComponent<Image>();
        image.sprite = Resources.Load<Sprite>("Menu/solbebid-eyes");
        image.color = new Color(1f, 1f, 1f, .62f);
        image.preserveAspect = true;
        image.raycastTarget = false;

        MenuEyes eyes = root.AddComponent<MenuEyes>();
        eyes.rect = rect;
        return eyes;
    }

    private void Update()
    {
        Vector2 normalized = new Vector2(
            Screen.width > 0 ? Input.mousePosition.x / Screen.width : .5f,
            Screen.height > 0 ? Input.mousePosition.y / Screen.height : .5f);
        Vector2 look = new Vector2((normalized.x - .5f) * 18f, (normalized.y - .5f) * 10f);
        rect.anchoredPosition = Vector2.SmoothDamp(rect.anchoredPosition,
            RestPosition + look, ref velocity, .45f, 30f, Time.unscaledDeltaTime);
    }
}
