namespace KillStreak;

public static class KillStreakFlavor
{
    public static string Title => "Crimson momentum";

    public static string TierName(int tier)
    {
        return tier switch
        {
            1 => "I",
            2 => "II",
            3 => "III",
            4 => "IV",
            5 => "V",
            6 => "VI",
            7 => "VII",
            8 => "VIII",
            9 => "IX",
            10 => "X",
            _ => "0"
        };
    }

    public static string BlurbForTier(int tier)
    {
        return tier switch
        {
            1 => "A vicious edge takes you: the land bleeds a little more into your pack.",
            2 => "You are no longer only hunting—you are unchaining the spoils of the field.",
            3 => "Prey is already memory by the time it falls; the world loosens its grip for you.",
            4 => "Wounds mark you as a storm with a name; carcasses are only where you passed.",
            5 => "The air tastes of claim and copper; the earth pays its share before you even kneel.",
            6 => "Crows argue over your leavings, but the feast was never in doubt.",
            7 => "Kings in stories hide behind walls—you walk the open and take tithe from teeth and bone.",
            8 => "Mercy is a story for others; to you, the last breath is a receipt stamped in crimson.",
            9 => "Nations barter in laws; you barter in the sound of life stopping—fair trade.",
            10 => "You are the closing line of a slaughter-prayer, the avatar of a harvest with no off-season.",
            _ => "The blood-oath still counts."
        };
    }
}
