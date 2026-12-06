using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LifeSystem : MonoBehaviour
{
    public Image Icon;
    public gamemanager GM;
    public string owner;//Check the life from player or enemy.
    public TextMeshProUGUI Ugui;
    int life;
    public Sprite Win; // 胜利状态下的头像
    public Sprite Dead; // 似了的头像

    TextMeshProUGUI hitLabel;

    public void ShowChange(int delta, string source)
    {
        if (hitLabel == null)
        {
            var obj = new GameObject("Hit amount", typeof(RectTransform), typeof(TextMeshProUGUI));
            hitLabel = obj.GetComponent<TextMeshProUGUI>();
            hitLabel.rectTransform.SetParent(Ugui.rectTransform, false);
            hitLabel.rectTransform.anchorMin = hitLabel.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            hitLabel.rectTransform.sizeDelta = new Vector2(Ugui.fontSize * 10f, Ugui.fontSize * 1.8f);
            hitLabel.font = Ugui.font;
            hitLabel.fontSize = Ugui.fontSize * 1.35f;
            hitLabel.fontStyle = FontStyles.Bold;
            hitLabel.alignment = TextAlignmentOptions.Center;
            hitLabel.raycastTarget = false;
            var shadow = obj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0.12f, 0.05f, 0.04f, 0.9f);
            shadow.effectDistance = new Vector2(1f, -2f);
        }
        StopAllCoroutines();
        hitLabel.text = source + " " + (delta > 0 ? "+" : "") + delta;
        hitLabel.color = delta > 0 ? new Color32(145, 235, 168, 255) : delta == 0 ? new Color32(165, 218, 245, 255) : new Color32(255, 157, 114, 255);
        StartCoroutine(FloatHit());
    }

    IEnumerator FloatHit()
    {
        hitLabel.gameObject.SetActive(true);
        for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / 0.72f)
        {
            hitLabel.alpha = 1f - Mathf.SmoothStep(0, 1, (t - 0.6f) / 0.4f);
            hitLabel.rectTransform.anchoredPosition = Vector2.up * Ugui.fontSize * (0.55f + t * 0.8f);
            hitLabel.rectTransform.localScale = Vector3.one * (1f + 0.22f * (1f - Mathf.Clamp01(t * 4f)));
            yield return null;
        }
        hitLabel.gameObject.SetActive(false);
    }
    private void Update()
    {

        if (this.gameObject.tag == "Enemylife")
        {
            life = GM.enemylife;
            Ugui.text = GameSettings.Pick("Life ", "生命 ") + GM.enemylife.ToString();
        }
        else if (this.gameObject.tag == "Playerlife")
        {
            life = GM.playerlife;
            Ugui.text = GameSettings.Pick("Life ", "生命 ") + GM.playerlife.ToString();
        }
        if (GM.canOver && life <= 0) { Icon.sprite = Dead; }
        if (GM.canOver == true && Icon.sprite != Dead) { Icon.sprite = Win; }
    }
}
