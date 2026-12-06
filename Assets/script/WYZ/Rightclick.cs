using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Rightclick : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
{
    CanvasGroup visibility;
    bool displaying;
    public TextAsset CardInformation;
    public GameObject info, my, eneimg;

    public TextMeshProUGUI infotext;
    public Sprite F, G, W;

    // Start is called before the first frame update
    void Start()
    {
        info = GameObject.Find("Information");
        if (info != null )
        {
            visibility = info.GetComponent<CanvasGroup>();
            if (visibility == null)
            {
                visibility = info.AddComponent<CanvasGroup>();
                visibility.alpha = 0;
            }
            visibility.blocksRaycasts = false;
            my = info.transform.GetChild(2).gameObject;
            eneimg = info.transform.GetChild(1).gameObject;
            infotext = info.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        }
    }

    void RefreshDescription()
    {
        if (tag == "fire")
        {
            my.GetComponent<Image>().sprite = F;
            eneimg.GetComponent<Image>().sprite = G;
        }

        if (tag == "grass")
        {
            my.GetComponent<Image>().sprite = G;
            eneimg.GetComponent<Image>().sprite = W;
        }
        if (tag == "water")
        {
            my.GetComponent<Image>().sprite = W;
            eneimg.GetComponent<Image>().sprite = F;
        }
        //���������ı�
        if (CardInformation != null && infotext != null)
        {
            string currentName = gameObject.name.Split('(')[0].Trim();
            string description = "";
            foreach (string line in CardInformation.text.Split('\n'))
            {
                string[] fields = line.Split(new[] { ',' }, 4);
                if (fields.Length < 3 || fields[1].Trim() != currentName)
                    continue;

                string english = fields[2].Trim();
                string chinese = fields.Length >= 4 ? fields[3].Trim() : "";
                description = GameSettings.Chinese && !string.IsNullOrEmpty(chinese)
                    ? chinese : english;
                break;
            }
            infotext.text = description;
        }
    }
    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Right || !visibility) return;
        var panel = (RectTransform)info.transform;
        var parent = (RectTransform)panel.parent;
        Vector2 pointer;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, eventData.position,
            eventData.pressEventCamera, out pointer)) return;

        RefreshDescription();
        Rect bounds = parent.rect;
        Rect box = panel.rect;
        const float gap = 12f;
        float left = pointer.x + gap;
        if (left + box.width > bounds.xMax) left = pointer.x - gap - box.width;
        float bottom = pointer.y + gap;
        if (bottom + box.height > bounds.yMax) bottom = pointer.y - gap - box.height;
        left = Mathf.Clamp(left, bounds.xMin, Mathf.Max(bounds.xMin, bounds.xMax - box.width));
        bottom = Mathf.Clamp(bottom, bounds.yMin, Mathf.Max(bounds.yMin, bounds.yMax - box.height));
        panel.localPosition = new Vector3(left - box.xMin, bottom - box.yMin, panel.localPosition.z);
        visibility.alpha = 1;
        displaying = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right) Hide();
    }

    void OnDisable() { Hide(); }

    void Hide()
    {
        if (displaying && visibility) visibility.alpha = 0;
        displaying = false;
    }
}