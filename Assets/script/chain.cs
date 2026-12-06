using UnityEngine;

public class chain : MonoBehaviour
{
    public int shield, heal, burn;
    public int eShield, eHeal, eBurn;

    public void ApplyRoundMarks(gamemanager game)
    {
        if (game.water == 2) shield += 2;
        if (game.enemyWater == 2) eShield += 2;
        if (game.water == 3) heal++;
        if (game.enemyWater == 3) eHeal++;
        if (game.grass == 2) burn++;
        if (game.enemyGrass == 2) eBurn++;
    }

    public int ConsumeMarks()
    {
        int count = shield + heal + burn + eShield + eHeal + eBurn;
        shield = heal = burn = eShield = eHeal = eBurn = 0;
        return count;
    }
}