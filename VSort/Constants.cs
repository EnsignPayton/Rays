namespace VSort;

public static class Constants
{
    public const int ArrayBase = 128;
    public const int HeaderHeight = 32;

    private const int Base = 256;
    private const int WidthMult = 3;
    private const int HeightMult = 2;
    
    public const int WindowWidth = WidthMult * Base;
    public const int WindowHeight = HeightMult * Base + HeaderHeight;
}