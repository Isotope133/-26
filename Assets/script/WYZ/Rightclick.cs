using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Rightclick : MonoBehaviour,IPointerEnterHandler,IPointerDownHandler,IPointerUpHandler
{
    createCard createCard;
    public TextAsset CardInformation;
    public GameObject info, my, eneimg;
    string[] Cardinf;
    public TextMeshProUGUI infotext;
    public Sprite F, G, W;
    string cardName, cardDescription;
    // Start is called before the first frame update
    void Start()
    {
        info = GameObject.Find("Information");
        if (info != null )
        {
            my = info.transform.GetChild(2).gameObject;
            eneimg = info.transform.GetChild(1).gameObject;
            infotext = info.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        }
    }

    // Update is called once per frame
    void Update()
    {


    }
    
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        //���Ŀ���ͼƬ
        //F սʿ G ��ʦ W ��ʿ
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
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            //�ƶ����������Ͻ�
            Vector3 newPosition = transform.position;
            newPosition.x += 200;
            newPosition.y += 140;

            info.GetComponent<RectTransform>().position = newPosition;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            info.GetComponent<RectTransform>().position = new Vector3(-1184, -145, 0);
        }
    }

}
    

