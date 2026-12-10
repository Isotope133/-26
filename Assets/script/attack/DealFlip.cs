using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class DealFlip : MonoBehaviour
{
    Graphic[] faces;
    float[] alphas;
    CanvasGroup input;
    bool previousRaycasts;
    Quaternion restingRotation;
    bool turning;
    GameObject back;

    public static DealFlip Cover(GameObject card)
    {
        var flip = card.AddComponent<DealFlip>();
        flip.faces = card.GetComponentsInChildren<Graphic>(true);
        flip.alphas = new float[flip.faces.Length];
        for (int i = 0; i < flip.faces.Length; i++)
        {
            CanvasRenderer renderer = flip.faces[i].canvasRenderer;
            flip.alphas[i] = renderer.GetAlpha();
            renderer.SetAlpha(0f);
        }
        flip.input = card.GetComponent<CanvasGroup>();
        if (!flip.input) flip.input = card.AddComponent<CanvasGroup>();
        flip.previousRaycasts = flip.input.blocksRaycasts;
        flip.input.blocksRaycasts = false;

        RectTransform frame = Panel(card.transform, "Card back", 0f, new Color32(230, 199, 139, 255));
        flip.back = frame.gameObject;
        var inset = Panel(frame, "Enamel", 0.025f, new Color32(35, 55, 70, 255));
        var border = Panel(inset, "Fine border", 0.065f, new Color32(182, 156, 111, 255));
        var field = Panel(border, "Field", 0.012f, new Color32(46, 69, 83, 255));
        var diamond = Panel(field, "Seal", 0.5f, new Color32(230, 199, 139, 255));
        float size = Mathf.Min(((RectTransform)card.transform).rect.width, ((RectTransform)card.transform).rect.height) * 0.19f;
        diamond.sizeDelta = Vector2.one * size;
        diamond.localRotation = Quaternion.Euler(0, 0, 45);
        Panel(diamond, "Inset", 0.14f, new Color32(52, 83, 92, 255));
        return flip;
    }

    static RectTransform Panel(Transform parent, string name, float inset, Color color)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)obj.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.one * inset;
        rect.anchorMax = Vector2.one * (1f - inset);
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var image = obj.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return rect;
    }

    public static IEnumerator RevealBatch(List<DealFlip> batch)
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        batch.RemoveAll(card => !card);
        if (batch.Count == 0) yield break;
        Canvas canvas = batch[0].GetComponentInParent<Canvas>().rootCanvas;
        Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        batch.Sort((a, b) =>
        {
            float ax = RectTransformUtility.WorldToScreenPoint(camera, a.transform.position).x;
            float bx = RectTransformUtility.WorldToScreenPoint(camera, b.transform.position).x;
            int order = ax.CompareTo(bx);
            return order != 0 ? order : a.transform.GetSiblingIndex().CompareTo(b.transform.GetSiblingIndex());
        });
        for (int i = 0; i < batch.Count; i++)
            batch[i].StartCoroutine(batch[i].Turn(0.20f + 0.11f * i));
    }

    IEnumerator Turn(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        restingRotation = transform.localRotation;
        turning = true;
        const float duration = 0.32f;
        for (float t = 0; t < 1; t += Time.unscaledDeltaTime / duration)
        {
            if (t >= 0.5f && back.activeSelf) ShowFace();
            float angle = t < 0.5f ? Mathf.SmoothStep(0, 90, t * 2)
                : Mathf.SmoothStep(-90, 0, (t - 0.5f) * 2);
            transform.localRotation = restingRotation * Quaternion.Euler(0, angle, 0);
            yield return null;
        }
        Destroy(this);
    }

    void ShowFace()
    {
        back.SetActive(false);
        for (int i = 0; i < faces.Length; i++)
            if (faces[i]) faces[i].canvasRenderer.SetAlpha(alphas[i]);
    }

    void OnDisable()
    {
        if (!back) return;
        ShowFace();
        if (turning) transform.localRotation = restingRotation;
        if (input) input.blocksRaycasts = previousRaycasts;
        Destroy(back);
    }
}