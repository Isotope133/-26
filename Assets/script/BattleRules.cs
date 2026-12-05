/// <summary>Pure battle calculations shared by both sides.</summary>
public static class BattleRules
{
    public static int CalculateDamage(int totalAttack, int fireCards)
    {
        if (fireCards == 3) return totalAttack + 3;
        if (fireCards == 2) return totalAttack + 1;
        return totalAttack;
    }
}