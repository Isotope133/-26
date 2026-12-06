/// <summary>Pure battle calculations shared by both sides.</summary>
public static class BattleRules
{
    // Same elements tie. Positive means the player's card wins this lane.
    public static int Compare(string player, string enemy)
    {
        if (player == enemy) return 0;
        if ((player == "fire" && enemy == "grass") ||
            (player == "grass" && enemy == "water") ||
            (player == "water" && enemy == "fire")) return 1;
        return -1;
    }

    public static int ResolveHit(int attack, int extraAttack, int multiplier, ref int shield)
    {
        int incoming = System.Math.Max(0, attack + extraAttack) * multiplier;
        int blocked = System.Math.Min(incoming, System.Math.Max(0, shield));
        shield -= blocked;
        return incoming - blocked;
    }
    public static int CalculateDamage(int totalAttack, int fireCards)
    {
        if (fireCards == 3) return totalAttack + 3;
        if (fireCards == 2) return totalAttack + 1;
        return totalAttack;
    }
}