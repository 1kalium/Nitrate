namespace Nitrate;

public static class ANSI
{
    public enum TextStyle
    {
        Reset,
        Bold,
        Dim,
        Italic,
        Underline,
        Blinking,
        Inverse,
        Hidden,
        Strikethrough,
    }
    
    public enum ColorFG
    {
        Black = 30,
        Red,
        Green,
        Yellow,
        Blue,
        Magenta,
        Cyan,
        White,
        Default,
        BrightBlack = 90,
        BrightRed,
        BrightGreen,
        BrightYellow,
        BrightBlue,
        BrightMagenta,
        BrightCyan,
        BrightWhite,
    }

    public enum ColorBG
    {
        Black = 40,
        Red,
        Green,
        Yellow,
        Blue,
        Magenta,
        Cyan,
        White,
        Default,
        BrightBlack = 100,
        BrightRed,
        BrightGreen,
        BrightYellow,
        BrightBlue,
        BrightMagenta,
        BrightCyan,
        BrightWhite,
    }
    
    public static string EraseLine()
    {
        return "\x1b[K";
    }
    
    public static string EraseScreen()
    {
        return "\x1b[2J";
    }

    public static string SetCursorPos(int y, int x)
    {
        return $"\x1b[{y + 1};{x + 1}H";
    }

    public static string ResetConsoleColor()
    {
        return "\x1b[0m";
    }
}