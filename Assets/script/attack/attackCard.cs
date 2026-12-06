using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class attackCard : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject manager;
    public gamemanager gamemanager;
    public GameObject card;
    public GameObject player1, player2, player3;
    public bool isChoose, isDraw;//判断这张牌有没有被选中
    bool choose;
    public GameObject position;//这张牌的生成位置，用来确认是card1-6中的哪个
    // Start is called before the first frame update
    private Color color;
    public TextMeshProUGUI text;
    createCard createCard;
    public string imformation;
    // Start is called before the first frame update
    void Start()
    {
        manager = GameObject.Find("gamemanager");
        gamemanager = manager.GetComponent<gamemanager>();
        player1 = GameObject.Find("player1");
        player2 = GameObject.Find("player2");
        player3 = GameObject.Find("player3");
        isChoose = false;
        position = GameObject.Find("attack card area");
        createCard = position.GetComponent<createCard>();
        color = GetComponent<Image>().color;
        text=transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        slots = new[] { player1.GetComponent<player>(), player2.GetComponent<player>(), player3.GetComponent<player>() };
        text.text = string.Empty;
        text.raycastTarget = false;
        text.enableWordWrapping = false;
        text.alignment = TextAlignmentOptions.Center;
        text.fontStyle |= FontStyles.Bold;
        text.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, text.fontSize * 2.5f);
        Canvas canvas = text.canvas.rootCanvas;
        Camera camera = canvas.worldCamera;
        Quaternion facing = canvas.renderMode == RenderMode.ScreenSpaceOverlay || camera == null
            ? canvas.transform.rotation : camera.transform.rotation;
        text.rectTransform.rotation = facing * Quaternion.Euler(0f, 0f, Mathf.Atan(0.35f) * Mathf.Rad2Deg);
        selectionSeal = SelectionSeal.Create(text, tag);
    }
    // Update is called once per frame
    void Update()
    {
        if (gamemanager.state == gamemanager.gamestate.start)
        {
            if (isDraw == true)
            {
                createCard.remake = false;
                Destroy(gameObject);
                createCard.LeftCardlist.Add(imformation);
                print("asd");
                
            }
        }
        if (gamemanager.state == gamemanager.gamestate.playing)
        {
            if (isChoose == true)
            {
                Destroy(gameObject);
                createCard.LeftCardlist.Add(imformation);
            }

        }
    }
    SelectionSeal selectionSeal;
    player[] slots;
    static readonly string[] SlotLabels = { "I", "II", "III" };

    void ToggleSelection()
    {
        if (isChoose)
        {
            card.GetComponent<player>().ClearSelection();
            card = null;
            text.text = string.Empty;
            isChoose = false;
            createCard.createNumber--;
        }
        else
        {
            int index = System.Array.FindIndex(slots, slot => slot.IsAvailable);
            if (index < 0) return;

            player slot = slots[index];
            slot.AssignSelection(tag, name.Split('(')[0], GetComponent<Image>().sprite);
            card = slot.gameObject;
            text.text = SlotLabels[index];
            isChoose = true;
            createCard.createNumber++;
        }

        selectionSeal.gameObject.SetActive(isChoose);
        gamemanager.fire = gamemanager.water = gamemanager.grass = 0;
        foreach (player slot in slots)
        {
            switch (slot.theColor)
            {
                case "fire": gamemanager.fire++; break;
                case "water": gamemanager.water++; break;
                case "grass": gamemanager.grass++; break;
            }
        }
        gamemanager.canStart = gamemanager.fire + gamemanager.water + gamemanager.grass == 3 && gamemanager.magicNum == 0;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            if (gamemanager.state == gamemanager.gamestate.beforeStart)//弃牌阶段
            {
                if (choose == false)
                {
                    if (gamemanager.drawCard < 3)
                    {
                        createCard.createNumber++;
                        isDraw = true;
                        print("color change");
                        color.a = 0.5f;
                        GetComponent<Image>().color = color;
                        gamemanager.drawCard++;
                        choose = true;
                    }
                }
                else if (choose == true)
                {
                    if (gamemanager.drawCard > 0)
                    {
                        createCard.createNumber--;
                        color.a = 1f;
                        GetComponent<Image>().color = color;
                        gamemanager.drawCard--;
                        isDraw = false;
                        choose = false;
                    }
                }
            }

            if (gamemanager.state == gamemanager.gamestate.start)//出牌阶段
            {
                ToggleSelection();
            }
        }
    }

    Vector3 restingScale;
    float hoverScale = 1f;

    void Awake()
    {
        restingScale = transform.localScale;
    }

    void LateUpdate()
    {
        float selectedScale = isChoose ? 0.04f : 0f;
        var target = restingScale * (hoverScale + selectedScale);
        transform.localScale = Vector3.Lerp(transform.localScale, target,
            1f - Mathf.Exp(-20f * Time.unscaledDeltaTime));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverScale = 1f;
        GetComponent<SortingGroup>().sortingOrder = 0;
    }
    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        hoverScale = 1.14f;
        GetComponent<SortingGroup>().sortingOrder = 1;
    }
}
