using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class gamemanager : MonoBehaviour
{
    public enum gamestate { beforeStart, start, playing, singlePhase,animation,chain1, chain2, end, gameover}//分别对应弃牌，出牌，对方出牌，结算四个阶段
    public enum gamestate2 { win, lose, draw}//每局的胜负
    public enum gamestate3 { magicStart, magicEnd, none }
    public gamestate state;
    public gamestate2 state2;
    public gamestate3 state3;
    public int number1, number2, number3;
    public int fire, water, grass, enemyFire, enemyWater, enemyGrass;//记录玩家和电脑每种颜色各出了多少张
    public bool canStart;
    public GameObject player1, player2, player3, enemy1, enemy2, enemy3;
    public int win, lose;//跟敌人对比时赢和输的次数
    public TextMesh text;
    public int drawCard;//弃牌的数量
    public int enemylife = 20, playerlife = 10;
    public int playerDamage, enemyDamage;
    public int magicNum;
    bool canDamage;
    public TextMesh e1, e2, e3;
    magicManager magicManager;
    int[] odd = {1, 3, 5, 7, 9, 11};
    int[] even = { 2, 4, 6, 8, 10, 12 };
    public bool canO, canE;
    public int beiLv;//双方的伤害的倍率
    public int f,w,g;
    string over;//游戏结束告知输赢
    public bool canOver;
    public TextMeshProUGUI winOrLose;
    public TextMeshProUGUI chainText;
    GameObject image;
    Color color;
    public int doubleattack = 0;
    public bool c1 = true, c2 = true, c3 = true;
    GameObject tutorial;
    public string GameEnd;
    // Start is called before the first frame update
    void Start()
    {
        player1 = GameObject.Find("player1");
        player2 = GameObject.Find("player2");
        player3 = GameObject.Find("player3");
        enemy1 = GameObject.Find("enemy1");
        enemy2 = GameObject.Find("enemy2");
        enemy3 = GameObject.Find("enemy3");
        Application.targetFrameRate = 60;
        state = gamestate.beforeStart;
        enemylife = 30; playerlife = 10;
        canDamage = true;
        state3 = gamestate3.none;
        magicManager = GetComponent<magicManager>();
        image = GameObject.Find("Image");
        color = image.GetComponent<Image>().color;
        tutorial = GameObject.Find("tutorial");
        GameSettings.ApplyPhaseFont(text);
        GameEnd = "hold";
    }

    // Update is called once per frame
    void Update()
    {
    
        if(state == gamestate.beforeStart)
        {
            chainText.text = null;
            text.text = GameSettings.Pick("Discard Phase", "弃牌阶段");
            beiLv = 1;
            image.GetComponent<Image>().color = Vector4.zero;
            e1.text = null;
            e2.text = null;
            e3.text = null;
            if (c1)
            {
                tutorial.SetActive(true);
            }
        }
        if (state == gamestate.start)
        {
            int chosen = fire + water + grass;
            text.text = GameSettings.Pick("Play ", "出牌 ") + chosen + "/3";
            if ((fire + water + grass == 3) && magicNum == 0)//玩家把三张牌选满
            {
                canStart = true;
            }
            else
                canStart = false;
            canDamage = true;
            chainT();
            c1 = false;
            if (c2)
            {
                tutorial.SetActive(true);
            }
        }
        if(state3 == gamestate3.magicEnd)
        {
            f = w = g = 0;
        }
        if(state == gamestate.playing)
        {
            text.text = GameSettings.Pick("Enemy Phase", "敌方阶段");

            chainText.text = null;
            image.GetComponent<Image>().color = Vector4.zero;
            e1.text = number1.ToString();
            e2.text = number2.ToString();
            e3.text = number3.ToString();
            if (c3)
            {
                tutorial.SetActive(true);
            }
        }
        if(state == gamestate.singlePhase)
        {
            text.text = GameSettings.Pick("Battle", "战斗");
        }
        if (state == gamestate.end)
        {
            text.text = GameSettings.Pick("Battle End", "战斗结束");
            drawCard = 0;
            if (canDamage)
            {
                canDamage = false;
                StartCoroutine(ShowAttack());
            }
        }
        if(state == gamestate.beforeStart)
        {
            fire = 0;
            water = 0;
            grass = 0;
            enemyFire = 0;
            enemyGrass = 0;
            enemyWater = 0;
            number1 = 0;
            number2 = 0;
            number3 = 0;
            win = 0;
            lose = 0;
            canStart = false;
            canDamage = false;
            doubleattack = 0;
        }
        //text.text = state.ToString();
        //////////////////////////////////////////////////////////////////////////////////////
        if(state != gamestate.gameover && !showingAttack)
        {
            if(playerlife <= 0)
            {
                canOver = true;
                over = "you lose";
                GameEnd = "PlayerLose";
                state = gamestate.gameover;
            }
            if (enemylife <= 0)
            {
                canOver = true;
                over = "you win";
                GameEnd = "PlayerWin";
                state = gamestate.gameover;
            }
        }
        if(state == gamestate.gameover)
        {
            winOrLose.text = over;
            if (GameEnd == "PlayerLose")
            {
                SceneManager.LoadScene("Lose");

            }
            if (GameEnd == "PlayerWin")
            {
                SceneManager.LoadScene("Win");

            }
        }
    }
    bool showingAttack;
    public bool CanLeaveBattleEnd => !canDamage && !showingAttack;
    int shieldUsed;

    // 在同一次结算中读取三张牌并消耗护盾，避免依赖各脚本的更新顺序。
    public void PrepareAttack(ref int shield, ref int enemyShield)
    {
        pDamage();
        eDamage();
        doubleattack = ExtraAttack(player1) + ExtraAttack(player2) + ExtraAttack(player3);
        shieldUsed = 0;
        if (win > lose) shieldUsed = Absorb(ref playerDamage, ref enemyShield);
        if (lose > win) shieldUsed = Absorb(ref enemyDamage, ref shield);
    }

    static int ExtraAttack(GameObject slot)
    {
        var card = slot.GetComponent<Single>();
        return card.single == "DoubleAttack(Clone)" ? card.ATK : 0;
    }

    static int Absorb(ref int damage, ref int shield)
    {
        int used = Mathf.Min(Mathf.Max(0, damage), Mathf.Max(0, shield));
        damage -= used;
        shield -= used;
        return used;
    }

    IEnumerator ShowAttack()
    {
        showingAttack = true;
        image.GetComponent<Image>().color = color;
        Vector3 normalScale = chainText.rectTransform.localScale;
        if (win == lose)
        {
            state2 = gamestate2.draw;
            chainText.text = GameSettings.Pick("Draw: both sides lose <b>1</b> HP", "平局：双方各失去 <b>1</b> 点生命");
            playerlife--;
            enemylife--;
        }
        else
        {
            bool playerWon = win > lose;
            state2 = playerWon ? gamestate2.win : gamestate2.lose;
            int remaining = playerWon ? playerDamage : enemyDamage;
            int fireBonus = BattleRules.CalculateDamage(0, playerWon ? fire : enemyFire);
            int extra = playerWon ? doubleattack : 0;
            string side = playerWon ? GameSettings.Pick("Player","玩家") : GameSettings.Pick("Enemy","敌方");
            string formula = (remaining + shieldUsed - fireBonus).ToString();
            chainText.text = side + GameSettings.Pick(" attack: ","攻击：") + formula;
            yield return PulseResult(normalScale);
            if (fireBonus != 0)
            {
                formula += " + " + fireBonus;
                chainText.text = GameSettings.Pick("Fire chain: ", "火焰连锁：") + formula;
                yield return PulseResult(normalScale);
            }
            if (shieldUsed != 0)
            {
                formula += " - " + shieldUsed;
                chainText.text = GameSettings.Pick("Shield: ", "护盾：") + formula;
                yield return PulseResult(normalScale);
            }
            if (extra != 0)
            {
                formula += " + " + extra;
                chainText.text = GameSettings.Pick("Double attack: ", "额外攻击：") + formula;
                yield return PulseResult(normalScale);
            }
            if (beiLv != 1) formula = "(" + formula + ") x " + beiLv;
            int damage = (remaining + extra) * beiLv;
            chainText.text = side + GameSettings.Pick(" hits: ","造成伤害：") + formula + " = <size=125%><b>" + damage + "</b></size>";
            if (playerWon) enemylife -= damage;
            else playerlife -= damage;
        }
        yield return PulseResult(normalScale);
        showingAttack = false;
    }

    IEnumerator PulseResult(Vector3 normalScale)
    {
        const float duration = 0.42f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float pulse = Mathf.Sin(Mathf.PI * Mathf.Clamp01(elapsed / 0.19f));
            chainText.rectTransform.localScale = normalScale * (1f + 0.08f * pulse);
            yield return null;
            elapsed += Time.unscaledDeltaTime;
        }
        chainText.rectTransform.localScale = normalScale;
    }
    public void enemy()//骰三个十二面骰
    {
        if(state == gamestate.playing)
        {
            int randomIndex = Random.Range(0, odd.Length);
            int randomIndex2 = Random.Range(0, odd.Length);
            int randomIndex3 = Random.Range(0, odd.Length);

            if (canO)
            {
                number1 = odd[randomIndex];
               
                number2 = odd[randomIndex2];
                
                number3 = odd[randomIndex3];
                canO = false;
                print("odd");
            }
            else if (canE)
            {
                number1 = even[randomIndex];
                
                number2 = even[randomIndex2];
                
                number3 = even[randomIndex3];
                canE = false;
                print("even");
            }
            else if(canE == false && canO == false)
            {
                number1 = Random.Range(1, 13);
                number2 = Random.Range(1, 13);
                number3 = Random.Range(1, 13);
                print("both");
            }
      
        }
        
    }
    // Keep these public methods for existing scene and script references.
    public void pDamage()
    {
        int attack = player1.GetComponent<Single>().ATK + player2.GetComponent<Single>().ATK + player3.GetComponent<Single>().ATK;
        playerDamage = BattleRules.CalculateDamage(attack, fire);
    }

    public void eDamage()
    {
        int attack = enemy1.GetComponent<enemy>().ATK + enemy2.GetComponent<enemy>().ATK + enemy3.GetComponent<enemy>().ATK;
        enemyDamage = BattleRules.CalculateDamage(attack, enemyFire);
    }
    void chainT()
    {
        if(state3 == gamestate3.magicStart)
        {
            image.GetComponent<Image>().color = color;
            if(magicManager.canSwap)
            {
                chainText.text = GameSettings.Pick("Exchange: Swap two enemy's attack tendency.", "交换两个敌方攻击倾向。");
            }
            if(magicManager.canTransF)
            {
                chainText.text = GameSettings.Pick("Let't NTR: Turn an enemy's attack tendency into minotaur.", "将一个敌方攻击倾向变为牛头怪。");
            }
            if (magicManager.canTransW)
            {
                chainText.text = GameSettings.Pick("Slime Time: Turn an enemy's attack tendency into slime.", "将一个敌方攻击倾向变为史莱姆。");
            }
            if (magicManager.canTransG)
            {
                chainText.text = GameSettings.Pick("Goblin Party: Turn an enemy's attack tendency into goblin.", "将一个敌方攻击倾向变为哥布林。");
            }
            if (magicManager.canOdd)
            {
                chainText.text = GameSettings.Pick("Odd!!: Enemy can only roll out odd number during this turn.", "本轮敌人只能掷出奇数。");
            }
            if (magicManager.canEven)
            {
                chainText.text = GameSettings.Pick("Even!!: Enemy can only roll out even number during this turn.", "本轮敌人只能掷出偶数。");
            }
            if (magicManager.canDouble)
            {
                chainText.text = GameSettings.Pick("True Hero Potion: During this turn, the damage X2.", "本轮伤害翻倍。");
            }

        }
        else
        {
            if (water == 2)
            {
                chainText.text = GameSettings.Pick("2 Water · +2 shield", "双水 · 护盾 +2");
                image.GetComponent<Image>().color = color;
            }
            if (water == 3)
            {
                chainText.text = GameSettings.Pick("3 Water · +1 healing mark", "三水 · 治疗 +1／回合");
                image.GetComponent<Image>().color = color;
            }
            if (grass == 2)
            {
                chainText.text = GameSettings.Pick("2 Grass · +1 burn mark", "双草 · 灼烧 +1／回合");
                image.GetComponent<Image>().color = color;
            }
            if (grass == 3)
            {
                chainText.text = GameSettings.Pick("3 Grass · Clear marks for 1 damage each", "三草 · 清除印记，每层造成 1 伤害");
                image.GetComponent<Image>().color = color;
            }
            if (fire == 2)
            {
                chainText.text = GameSettings.Pick("2 Fire · +1 damage on win", "双火 · 胜时伤害 +1");
                image.GetComponent<Image>().color = color;
            }
            if (fire == 3)
            {
                chainText.text = GameSettings.Pick("3 Fire · +3 damage on win", "三火 · 胜时伤害 +3");
                image.GetComponent<Image>().color = color;
            }
            if (fire <= 1 && water <= 1 && grass <= 1)
            {
                chainText.text = null;
                image.GetComponent<Image>().color = Vector4.zero;
            }

        }

    }
}
