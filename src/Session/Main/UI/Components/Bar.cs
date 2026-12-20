namespace Nitrate.Main.Components;

using static MainSession;

public class Bar : Window
{
    public Bar()
    {
        // Set inherent attributes
        Height = 1;
        Width = Console.WindowWidth;
        SetColorAttr(ANSI.ColorFG.Black, ANSI.ColorBG.White);
    }
}