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

        if (!cardBackSprite) cardBackSprite = Resources.Load<Sprite>("CompassCardBack");
        flip.back = new GameObject("Card back", typeof(RectTransform), typeof(Image));
        var rect = (RectTransform)flip.back.transform;
        rect.SetParent(card.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        var image = flip.back.GetComponent<Image>();
        image.sprite = cardBackSprite;
        if (!foilMaterial)
        {
            Shader shader = Resources.Load<Shader>("CardBackFoil");
            if (shader && shader.isSupported)
                foilMaterial = new Material(shader) { hideFlags = HideFlags.DontSave };
        }
        if (foilMaterial) image.material = foilMaterial;
        image.raycastTarget = false;
        return flip;
    }

    static Material foilMaterial;
    static Sprite cardBackSprite;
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