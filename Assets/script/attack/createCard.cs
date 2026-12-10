using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class createCard : MonoBehaviour
{
    public bool isEmpty;//用来判断这个位置有没有手牌，这个a貌似没有啥用
    public gamemanager gamemanager;
    public int cardChoice;//用于随机生成三种牌
    public GameObject fireCard, waterCard, grassCard;//三种攻击牌
    public GameObject mouse;
    public bool remake;//弃牌
    bool createC;
    int number;
    public int createNumber;
    int a;

    public TextAsset Database;
    public List<string> LeftCardlist = new List<string>();
    List<GameObject> Handcard = new List<GameObject>();
    string[] Carddata;
    // Start is called before the first frame update
    void Start()
    {
        isEmpty = true;
        a = 3;
  
        createNumber = 3;
        Carddata = Database.text.Split("\n");
        LeftCardlist = Carddata.ToList();
    }


    // Update is called once per frame

    void Update()
    {
        if (gamemanager.state == gamemanager.gamestate.beforeStart)
        {
            if (remake == false)
            {
                create();
                createNumber = 0;
                remake = true;
                
            }
            
        }
        a = transform.childCount;
        if (gamemanager.state == gamemanager.gamestate.start)
        {

            
            if (remake == false)
            {

                create();
                createNumber = 0;
                remake = true;
            }
        }
    }
    void create()
    {
        var dealt = new List<DealFlip>();
        while (transform.childCount < (a + (createNumber)))
        {
            if (LeftCardlist.Count == 0)
            {
                Debug.LogWarning("LeftCardlist 为空，无法创建更多卡牌。");
                break;
            }
            int randomIndex = Random.Range(0, LeftCardlist.Count);
            string selectedCard = LeftCardlist[randomIndex];

            string[] cardInfo = selectedCard.Split(',');
            if (cardInfo.Length < 2)
            {
                Debug.Log($"无效的卡牌信息:" + selectedCard);
                LeftCardlist.RemoveAt(randomIndex);
                continue;
            }
            string cardType = cardInfo[0].Trim();
            string cardName = cardInfo[1].Trim();

            GameObject cardObject = null;
            GameObject prefab = Resources.Load<GameObject>(cardName);
            if (prefab == null || prefab.GetComponent<attackCard>() == null)
            {
                Debug.LogWarning("Attack card prefab is missing or invalid: " + cardName);
                LeftCardlist.RemoveAt(randomIndex);
                continue;
            }
            cardObject = Instantiate(prefab, transform);
            dealt.Add(DealFlip.Cover(cardObject));
            cardObject.GetComponent<attackCard>().imformation = selectedCard;
            if (cardObject != null)
            {
                Handcard.Add(cardObject);
            }

            LeftCardlist.Remove(selectedCard);


        }
        if (dealt.Count > 0) StartCoroutine(DealFlip.RevealBatch(dealt));
    }
}
