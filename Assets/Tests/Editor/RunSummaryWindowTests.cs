using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RunSummaryWindowTests
{
    [Test]
    public void LongestRunFitsWithoutOverflowOrTruncation()
    {
        GameObject canvas = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas));
        try
        {
            ((RectTransform)canvas.transform).sizeDelta = new Vector2(800f, 600f);
            RunSummaryView summary = RunSummaryView.Show(WindowPreview.LongestRun(), () => { },
                "Close", canvas.transform, 50);
            Transform card = summary.transform.Find("Backdrop/Summary card");
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)card);
            Canvas.ForceUpdateCanvases();

            foreach (TMP_Text text in card.GetComponentsInChildren<TMP_Text>(true))
            {
                if (string.IsNullOrWhiteSpace(text.text)) continue;
                text.ForceMeshUpdate(true, true);
                string context = $"{text.name} = {text.text}; rect {text.rectTransform.rect.size}";
                Assert.That(text.isTextOverflowing, Is.False, context);
                Assert.That(text.isTextTruncated, Is.False, context);
                foreach (TMP_Text other in text.transform.parent.GetComponentsInChildren<TMP_Text>())
                    if (other != text && other.transform.parent == text.transform.parent)
                        Assert.That(Overlap(text, other), Is.False, $"{context} overlaps {other.text}");
            }
        }
        finally
        {
            Object.DestroyImmediate(canvas);
        }
    }

    private static bool Overlap(TMP_Text one, TMP_Text two)
    {
        Bounds a = one.textBounds;
        Bounds b = two.textBounds;
        Vector3 aMin = one.transform.TransformPoint(a.min), aMax = one.transform.TransformPoint(a.max);
        Vector3 bMin = two.transform.TransformPoint(b.min), bMax = two.transform.TransformPoint(b.max);
        return aMin.x < bMax.x && bMin.x < aMax.x && aMin.y < bMax.y && bMin.y < aMax.y;
    }
}
