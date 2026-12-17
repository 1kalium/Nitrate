namespace Nitrate.Main.Components;

using static MainSession;

public class BarTest : WindowBase
{
    public BarTest()
    {
        // Set inherent attributes
        Height = 1;
        Width = Console.WindowWidth;
        SetColorAttr(ANSI.ColorFG.Black, ANSI.ColorBG.White);
    }
}