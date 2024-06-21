public class Rules
{
    public static float ArmorToDamageReduction(int armor)
    {
        return ((float)armor) / ((float)armor + 50f);
    }
}
