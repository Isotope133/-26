using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class createMagic : MonoBehaviour
{
    public gamemanager gamemanager;
    public GameObject Swap, tF, tW, tG, odd, even, doubleD;
    bool canCreate;
    public int createNum, maxNum, existNum, drawNum;
    int existNum2;
    int choice;
    public bool draw;
    public TextAsset Database;
    public List<string> LeftCardlist = new List<string>();
    string[] Carddata;
    // Start is called before the first frame update
    void Start()
    {
        Carddata = Database.text.Split("\n");
        LeftCardlist = Carddata.ToList();
        canCreate = true;
        createNum = 2;
        maxNum = 4;
        existNum2 = existNum;
    }

    // Update is called once per frame
    void Update()
    {
        if(gamemanager.state == gamemanager.gamestate.beforeStart)
        {
            if(canCreate == true)
            {
                create();
                canCreate = false;
            }
        }
        if(gamemanager.state == gamemanager.gamestate.start)
        {
            if(draw == true)
            {
                createNum = drawNum;
                create();
                draw = false;
            }
        }
        if(gamemanager.state == gamemanager.gamestate.end)
        {
            drawNum = 0;
            if(maxNum - existNum > 2)
            {
                createNum = 2;
            }
            else
                createNum = maxNum - existNum;

            canCreate = true;
            existNum2 = existNum;
        }
        
    }

    void create()
    {
        var dealt = new List<DealFlip>();
        //while(transform.childCount < existNum2 + createNum)
        int created = 0;
        while (created < createNum)
        {
            if (LeftCardlist.Count == 0)
            {
                Debug.LogWarning("Magic card deck is empty.");
                break;
            }
            int randomIndex = Random.Range(0, LeftCardlist.Count);
            string selectedCard = LeftCardlist[randomIndex];
            string cardName = selectedCard.Trim();
            if (string.IsNullOrEmpty(cardName))
            {
                Debug.Log($"无效的m卡牌信息:" + selectedCard);
                LeftCardlist.RemoveAt(randomIndex);
                continue;
            }
            GameObject cardObject = null;
            GameObject prefab = Resources.Load<GameObject>(cardName);
            if (prefab == null || prefab.GetComponent<magicCard>() == null)
            {
                Debug.Log($"无效的m卡牌信息2:" + selectedCard);
                LeftCardlist.RemoveAt(randomIndex);
                continue;
            }
            cardObject = Instantiate(prefab, transform);
            dealt.Add(DealFlip.Cover(cardObject));
            cardObject.GetComponent<magicCard>().information = selectedCard;
            LeftCardlist.Remove(selectedCard);
            existNum++;
            created++;
        }
        if (dealt.Count > 0) StartCoroutine(DealFlip.RevealBatch(dealt));
    }
}
