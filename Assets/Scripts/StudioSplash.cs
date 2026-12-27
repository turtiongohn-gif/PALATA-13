using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Shows the ZOLOVMI Studio credit automatically when the game starts.
/// Uses built-in Unity UI; no external assets or packages are required.
/// </summary>
public class StudioSplash : MonoBehaviour
{
    [SerializeField] private float visibleSeconds = 2.6f;
    [SerializeField] private float fadeSeconds = 0.65f;

    private IEnumerator Start()
    {
        BuildSplash();
        yield return new WaitForSecondsRealtime(visibleSeconds);

        CanvasGroup group = GetComponentInChildren<CanvasGroup>();
        if (group != null)
        {
            float elapsed = 0f;
            while (elapsed < fadeSeconds)
            {
                elapsed += Time.unscaledDeltaTime;
                group.alpha = 1f - Mathf.Clamp01(elapsed / fadeSeconds);
                yield return null;
            }
        }

        Destroy(gameObject);
    }

    private void BuildSplash()
    {
        GameObject canvasObject = new GameObject("ZOLOVMI Studio Splash Canvas");
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 32000;
        canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1080, 1920);
        canvasObject.AddComponent<GraphicRaycaster>();

        CanvasGroup group = canvasObject.AddComponent<CanvasGroup>();

        GameObject background = new GameObject("Background");
        background.transform.SetParent(canvasObject.transform, false);
        Image bg = background.AddComponent<Image>();
        bg.color = new Color(0.015f, 0.018f, 0.022f, 1f);
        RectTransform bgRect = bg.rectTransform;
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        GameObject labelObject = new GameObject("Studio Credit");
        labelObject.transform.SetParent(canvasObject.transform, false);
        Text label = labelObject.AddComponent<Text>();
        label.text = "СОЗДАНО\nZOLOVMI STUDIO";
        label.alignment = TextAnchor.MiddleCenter;
        label.color = new Color(0.86f, 0.86f, 0.84f, 1f);
        label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        label.fontSize = 58;
        label.lineSpacing = 1.25f;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform rect = label.rectTransform;
        rect.anchorMin = new Vector2(0.08f, 0.42f);
        rect.anchorMax = new Vector2(0.92f, 0.58f);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
