using TMPro;
using UnityEngine;
using UnityEngine.UI;

// A compact enamel cartouche behind the slot numeral, drawn at UI resolution.
public sealed class SelectionSeal : MaskableGraphic
{
    static readonly Color32 Gold = new Color32(228, 195, 132, 255);
    static readonly Color32 Ink = new Color32(31, 34, 47, 250);
    Color32 enamel;

    public static SelectionSeal Create(TextMeshProUGUI label, string element)
    {
        var obj = new GameObject("Selection seal", typeof(RectTransform), typeof(CanvasRenderer), typeof(SelectionSeal));
        var seal = obj.GetComponent<SelectionSeal>();
        RectTransform source = label.rectTransform;
        RectTransform rect = seal.rectTransform;
        rect.SetParent(source.parent, false);
        rect.anchorMin = rect.anchorMax = (source.anchorMin + source.anchorMax) * 0.5f;
        rect.localPosition = source.localPosition;
        rect.localRotation = source.localRotation;
        rect.localScale = source.localScale;
        rect.sizeDelta = new Vector2(label.fontSize * 2.15f, label.fontSize * 1.18f);
        rect.SetSiblingIndex(source.GetSiblingIndex());
        seal.raycastTarget = false;
        seal.enamel = element == "fire" ? new Color32(108, 48, 44, 255)
            : element == "water" ? new Color32(37, 71, 99, 255) : new Color32(42, 78, 66, 255);
        label.color = new Color32(255, 245, 220, 255);
        obj.SetActive(false);
        return seal;
    }

    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Rect r = rectTransform.rect;
        float h = r.height * 0.5f;
        float w = r.width * 0.5f;
        Hexagon(mesh, w, h, Gold);
        Hexagon(mesh, w - h * 0.10f, h * 0.92f, Ink);
        Hexagon(mesh, w - h * 0.28f, h * 0.77f, enamel);
        Diamond(mesh, -w + h * 0.39f, h * 0.10f);
        Diamond(mesh, w - h * 0.39f, h * 0.10f);
    }

    static void Hexagon(VertexHelper mesh, float w, float h, Color32 tint)
    {
        int first = mesh.currentVertCount;
        float shoulder = w - h * 0.52f;
        mesh.AddVert(new Vector2(-w, 0), tint, Vector2.zero);
        mesh.AddVert(new Vector2(-shoulder, h), tint, Vector2.zero);
        mesh.AddVert(new Vector2(shoulder, h), tint, Vector2.zero);
        mesh.AddVert(new Vector2(w, 0), tint, Vector2.zero);
        mesh.AddVert(new Vector2(shoulder, -h), tint, Vector2.zero);
        mesh.AddVert(new Vector2(-shoulder, -h), tint, Vector2.zero);
        for (int i = 1; i < 5; i++)
            mesh.AddTriangle(first, first + i, first + i + 1);
    }

    static void Diamond(VertexHelper mesh, float x, float radius)
    {
        int first = mesh.currentVertCount;
        mesh.AddVert(new Vector2(x - radius, 0), Gold, Vector2.zero);
        mesh.AddVert(new Vector2(x, radius * 1.5f), Gold, Vector2.zero);
        mesh.AddVert(new Vector2(x + radius, 0), Gold, Vector2.zero);
        mesh.AddVert(new Vector2(x, -radius * 1.5f), Gold, Vector2.zero);
        mesh.AddTriangle(first, first + 1, first + 2);
        mesh.AddTriangle(first, first + 2, first + 3);
    }
}