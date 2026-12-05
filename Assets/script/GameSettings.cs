using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSettings : MonoBehaviour
{
    const string LanguageKey = "Bratle.Language", VolumeKey = "Bratle.MusicVolume";
    public static bool Chinese => PlayerPrefs.GetInt(LanguageKey, 0) == 1;
    public static string Pick(string english, string chinese) => Chinese ? chinese : english;
    static Font uiFont;
    static TMP_FontAsset fallback;
    public static void ApplyPhaseFont(TextMesh label)
    {
        if (!Chinese || !label || !uiFont) return;
        label.font = uiFont;
        label.GetComponent<MeshRenderer>().sharedMaterial = uiFont.material;
    }
    readonly Dictionary<TMP_Text,string> originals = new Dictionary<TMP_Text,string>();
    GameObject panel;
    Text settingsLabel, title, volumeLabel, closeLabel;
    float volume;
    readonly Dictionary<AudioSource,float> tracks = new Dictionary<AudioSource,float>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Install()
    {
        var host = new GameObject("Game Settings");
        DontDestroyOnLoad(host);
        host.AddComponent<GameSettings>();
    }

    void Awake()
    {
        volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 1f));
        uiFont = Resources.Load<Font>("NotoSansSC");
        SceneManager.sceneLoaded += Loaded;
    }
    void OnDestroy() { SceneManager.sceneLoaded -= Loaded; }
    void Loaded(Scene scene, LoadSceneMode mode)
    {
        originals.Clear();
        tracks.Clear();
        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var source in root.GetComponentsInChildren<AudioSource>(true))
                if (source.clip && source.loop) tracks[source] = source.volume;
            foreach (var label in root.GetComponentsInChildren<TMP_Text>(true))
                originals[label] = label.text;
        }
        ApplyVolume();
        ApplyLanguage();
        if (scene.name == "Start") BuildMenu();
    }
    void ApplyVolume()
    {
        foreach (var track in tracks) if (track.Key) track.Key.volume = track.Value * volume;
    }
    void ApplyLanguage()
    {
        if (Chinese && !fallback && uiFont)
        {
            fallback = TMP_FontAsset.CreateFontAsset(uiFont);
            if (fallback) TMP_Settings.fallbackFontAssets.Add(fallback);
        }
        foreach (var item in originals)
            if (item.Key) item.Key.text = Chinese ? Translate(item.Value) : item.Value;
    }

    static string Translate(string value)
    {
        switch(value)
        {
            case "Start": return "开始对局";
            case "Quit": return "退出游戏";
            case "Cardlist": return "卡牌图鉴";
            case "Button": return "返回";
        }
        if (string.IsNullOrEmpty(value) || !value.StartsWith("ATK:")) return value;
        string line = Regex.Replace(value, @"\s+", " ");
        string rules = line.Contains("become 0") ? "对位敌牌攻击力变为 0。" :
            line.Contains("cards' attack point - 1") ? "所有敌牌攻击力 −1。" :
            line.Contains("burn marks") ? "给予敌方 1 层灼烧。" :
            line.Contains("cards' attack point +1") ? "所有己方卡牌攻击力 +1。" :
            line.Contains("life - 2") ? "敌方失去 2 点生命。" :
            line.Contains("life point +2") ? "恢复 2 点生命。" :
            line.Contains("attack point -1") ? "对位敌牌攻击力 −1。" :
            line.Contains("twice") ? "赢下本轮时，此牌造成双倍伤害。" : "无额外效果。";
        string[] cues = {"Don't heart","Long may","Bonk","Fireball","1D6","Hey!","Bro think","That's why","I like","Sharpest","Ah Hah","Fighter using"};
        string[] quotes = {"别再伤我的心了。","愿太阳长明！","咚！","火球术！","1D6+2D8+4","只有攻击加成，也不能说战士就普通吧？","他还以为这回合能活下来！","这就是我喜欢魔法的原因。","我喜欢这个～","最锋利的矛还是最硬的盾？当然是最锋利的盾！","上吧！等等，他们有几个圣骑士？","战士挥剑扫平敌人……其实他就是挥着玩。"};
        int index = System.Array.FindIndex(cues, cue => line.Contains(cue));
        return "攻击力 " + Regex.Match(line, @"\d+").Value + "\n" + rules + (index < 0 ? "" : "\n「"+quotes[index]+"」");
    }

    static RectTransform Box(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        return rect;
    }
    static Text Label(RectTransform rect, string value)
    {
        var label = rect.gameObject.AddComponent<Text>();
        label.font = uiFont;
        label.fontSize = 24;
        label.alignment = TextAnchor.MiddleCenter;
        label.text = value;
        label.raycastTarget = false;
        return label;
    }
    static readonly Vector2 Center = new Vector2(.5f,.5f);
    static Text Action(RectTransform rect, string value, UnityEngine.Events.UnityAction click)
    {
        var bg = rect.gameObject.AddComponent<Image>();
        bg.color = new Color(.13f,.33f,.31f);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = bg;
        button.onClick.AddListener(click);
        return Label(Box(rect,"Label",Center,Vector2.zero,rect.sizeDelta),value);
    }
    void BuildMenu()
    {
        var canvas = new GameObject("Settings UI",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var c = canvas.GetComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = 100;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280,720);
        scaler.matchWidthOrHeight = .5f;
        settingsLabel = Action(Box(canvas.transform,"Settings",Vector2.one,new Vector2(-95,-42),new Vector2(150,48)),"",()=>panel.SetActive(true));
        var veil = Box(canvas.transform,"Settings overlay",Center,Vector2.zero,Vector2.zero);
        veil.anchorMin = Vector2.zero; veil.anchorMax = Vector2.one;
        veil.gameObject.AddComponent<Image>().color = new Color(0,0,0,.8f);
        panel = veil.gameObject;
        var card = Box(veil,"Panel",Center,Vector2.zero,new Vector2(480,330));
        card.gameObject.AddComponent<Image>().color = new Color(.06f,.14f,.14f);
        title = Label(Box(card,"Heading",Center,new Vector2(0,115),new Vector2(400,44)),"");
        volumeLabel = Label(Box(card,"Volume",Center,new Vector2(0,56),new Vector2(415,40)),"");
        var bar = Box(card,"Music slider",Center,new Vector2(0,15),new Vector2(355,26));
        bar.gameObject.AddComponent<Image>().color = new Color(.18f,.28f,.27f);
        var knob = Box(bar,"Handle",Center,Vector2.zero,new Vector2(20,34));
        var graphic = knob.gameObject.AddComponent<Image>();
        var slider = bar.gameObject.AddComponent<Slider>();
        slider.handleRect = knob; slider.targetGraphic = graphic; slider.value = volume;
        slider.onValueChanged.AddListener(v=>{volume=v; PlayerPrefs.SetFloat(VolumeKey,v); ApplyVolume(); Refresh();});
        Action(Box(card,"Chinese",Center,new Vector2(-94,-46),new Vector2(172,45)),"简体中文",()=>SetLanguage(1));
        Action(Box(card,"English",Center,new Vector2(94,-46),new Vector2(172,45)),"English",()=>SetLanguage(0));
        closeLabel = Action(Box(card,"Done",Center,new Vector2(0,-112),new Vector2(182,47)),"",()=>{PlayerPrefs.Save();panel.SetActive(false);});
        Refresh();
        panel.SetActive(false);
    }
    void SetLanguage(int lang)
    {
        PlayerPrefs.SetInt(LanguageKey,lang);
        PlayerPrefs.Save();
        ApplyLanguage();
        Refresh();
    }
    void Refresh()
    {
        settingsLabel.text = title.text = Pick("Settings","设置");
        volumeLabel.text = Pick("Music volume","背景音乐音量") + "   " + Mathf.RoundToInt(volume*100) + "%";
        closeLabel.text = Pick("Done","完成");
    }
}