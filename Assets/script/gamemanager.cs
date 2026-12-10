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
    chain marks;
    public TextMesh e1, e2, e3;
    magicManager magicManager;
    int[] odd = {1, 3, 5, 7, 9, 11};
    int[] even = { 2, 4, 6, 8, 10, 12 };
    public bool canO, canE;
    public int beiLv;//双方的伤害的倍率
    public int f,w,g;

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

        state3 = gamestate3.none;
        marks = GetComponent<chain>();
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

            doubleattack = 0;
        }
    }

    void FinishRound()
    {
        if (playerlife > 0 && enemylife > 0) return;
        canOver = true;
        state = gamestate.gameover;
        if (playerlife <= 0 && enemylife <= 0)
        {
            GameEnd = "Draw";
            winOrLose.text = GameSettings.Pick("Draw", "平局");
            chainText.text = GameSettings.Pick("Both defeated · NEXT to return", "双方同时倒下 · 点击 NEXT 返回");
            return;
        }
        bool victory = enemylife <= 0;
        GameEnd = victory ? "PlayerWin" : "PlayerLose";
        SceneManager.LoadScene(victory ? "Win" : "Lose");
    }

    LifeSystem[] lifeDisplays;
    void ChangeHealth(bool playerSide, int delta, string source)
    {
        if (playerSide) playerlife += delta;
        else enemylife += delta;
        if (lifeDisplays == null) lifeDisplays = FindObjectsOfType<LifeSystem>();
        string target = playerSide ? "Playerlife" : "Enemylife";
        foreach (var display in lifeDisplays)
            if (display.GM == this && display.CompareTag(target)) display.ShowChange(delta, source);
    }

    public IEnumerator ShowHealthEffect(int playerDelta, int enemyDelta, string source)
    {
        if (playerDelta == 0 && enemyDelta == 0) yield break;
        chainText.text = source;
        if (playerDelta != 0) ChangeHealth(true, playerDelta, source);
        if (enemyDelta != 0) ChangeHealth(false, enemyDelta, source);
        yield return new WaitForSecondsRealtime(0.75f);
    }

    bool showingAttack;
    public bool CanLeaveBattleEnd => state == gamestate.end && !showingAttack;
    int shieldUsed;

    public void BeginClashes()
    {
        if (state != gamestate.singlePhase) return;
        state = gamestate.animation;
        StartCoroutine(PlayClashes());
    }

    IEnumerator PlayClashes()
    {
        win = lose = 0;
        image.GetComponent<Image>().color = color;
        showingAttack = true;
        marks.ApplyRoundMarks(this);
        yield return player1.GetComponent<Single>().ApplyEffect(this);
        yield return player2.GetComponent<Single>().ApplyEffect(this);
        yield return player3.GetComponent<Single>().ApplyEffect(this);
        GameObject[] allies = { player1, player2, player3 };
        GameObject[] foes = { enemy1, enemy2, enemy3 };
        string[] numerals = { "I", "II", "III" };
        var scores = new BattleRules.LaneScore[allies.Length];
        var score = new BattleRules.LaneScore();
        for (int i = 0; i < allies.Length; i++)
        {
            score = score.Next(allies[i].GetComponent<player>().theColor, foes[i].GetComponent<enemy>().color);
            scores[i] = score;
        }
        win = score.PlayerWins;
        lose = score.EnemyWins;
        for (int i = 0; i < allies.Length; i++)
            yield return Clash(allies[i], foes[i], numerals[i], scores[i]);
        if (grass == 3 || enemyGrass == 3)
        {
            int total = marks.ConsumeMarks();
            yield return ShowHealthEffect(enemyGrass == 3 ? -total : 0, grass == 3 ? -total : 0,
                GameSettings.Pick("Grass chain", "三草引爆"));
        }
        PrepareAttack(ref marks.shield, ref marks.eShield);
        state = gamestate.end;
        yield return ShowAttack();
        yield return ShowHealthEffect(-marks.eBurn, -marks.burn, GameSettings.Pick("Burn", "灼烧"));
        yield return ShowHealthEffect(marks.heal, marks.eHeal, GameSettings.Pick("Healing", "治疗"));
        FinishRound();
        showingAttack = false;
    }

    IEnumerator Clash(GameObject ally, GameObject foe, string numeral, BattleRules.LaneScore score)
    {
        Transform a = ally.transform, b = foe.transform;
        Vector3 homeA = a.position, homeB = b.position;
        int result = score.Result;
        chainText.text = numeral;
        const float impact = 0.24f;
        const float duration = 0.65f;
        bool revealed = false;
        for (float t = 0; ; t += Time.unscaledDeltaTime)
        {
            float reach = t < impact ? Mathf.SmoothStep(0, 1, t / impact)
                : 1 - Mathf.SmoothStep(0, 1, (t - impact) / 0.22f);
            a.position = Vector3.Lerp(homeA, homeB, reach * (result < 0 ? 0.12f : 0.36f));
            b.position = Vector3.Lerp(homeB, homeA, reach * (result > 0 ? 0.12f : 0.36f));
            if (!revealed && t >= impact)
            {
                revealed = true;
                string outcome = result == 0 ? GameSettings.Pick("Tie", "平手")
                    : result > 0 ? GameSettings.Pick("Player wins", "我方胜") : GameSettings.Pick("Enemy wins", "敌方胜");
                chainText.text = numeral + "   " + outcome + "   " + score.PlayerWins + " : " + score.EnemyWins;
            }
            if (t >= duration) break;
            yield return null;
        }
        a.position = homeA;
        b.position = homeB;
    }

    public void PrepareAttack(ref int shield, ref int enemyShield)
    {
        pDamage();
        eDamage();
        doubleattack = ExtraAttack(player1) + ExtraAttack(player2) + ExtraAttack(player3);
        int before = win > lose ? enemyShield : shield;
        if (win > lose) playerDamage = BattleRules.ResolveHit(playerDamage, doubleattack, beiLv, ref enemyShield);
        if (lose > win) enemyDamage = BattleRules.ResolveHit(enemyDamage, 0, beiLv, ref shield);
        shieldUsed = before - (win > lose ? enemyShield : shield);
    }
    static int ExtraAttack(GameObject slot)
    {
        var card = slot.GetComponent<Single>();
        return card.single == "DoubleAttack(Clone)" ? card.ATK : 0;
    }

    IEnumerator ShowAttack()
    {
        image.GetComponent<Image>().color = color;
        Vector3 normalScale = chainText.rectTransform.localScale;
        if (win == lose)
        {
            state2 = gamestate2.draw;
            chainText.text = GameSettings.Pick("Draw: both sides lose <b>1</b> HP", "平局：双方各失去 <b>1</b> 点生命");
            string source = GameSettings.Pick("Tie", "平手");
            ChangeHealth(true, -1, source);
            ChangeHealth(false, -1, source);
        }
        else
        {
            bool playerWon = win > lose;
            state2 = playerWon ? gamestate2.win : gamestate2.lose;
            int damage = playerWon ? playerDamage : enemyDamage;
            string target = playerWon ? GameSettings.Pick("Enemy", "敌方") : GameSettings.Pick("Player", "我方");
            string block = shieldUsed > 0 ? GameSettings.Pick("Blocked ", "护盾抵消 ") + shieldUsed + "   " : "";
            chainText.text = block + target + "  <size=125%><b>" + (damage > 0 ? "-" : "") + damage + "</b></size> HP";
            ChangeHealth(!playerWon, -damage, damage == 0 ? GameSettings.Pick("No damage", "无伤害") : GameSettings.Pick("Attack", "攻击"));
        }
        yield return PulseResult(normalScale);
        yield return new WaitForSecondsRealtime(0.35f);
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
