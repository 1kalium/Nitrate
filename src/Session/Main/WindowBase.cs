namespace Nitrate.Main;

using static MainSession;

public class WindowBase
{
    public int X;
    public int Y;
    public int Width;
    public int Height;
    public int XOffset;
    public int YOffset;
    public string Body;
    public bool Focused = false;
    private ConsoleColor _foregroundColor = ConsoleColor.White;
    private ConsoleColor _backgroundColor = ConsoleColor.Black;

    public WindowBase(int x, int y, int width, int height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public void SetColor(ConsoleColor foreground, ConsoleColor background)
    {
        _foregroundColor = foreground;
        _backgroundColor = background;
    }

    public void Render()
    {
        // Runs regardless if in focus or not
        Console.ForegroundColor = _foregroundColor;
        Console.BackgroundColor = _backgroundColor;

        for (int row = 0; row < Height; ++row)
        {
            ScrBuffer.Append($"\x1b[{X};{Y + row}H");
            ScrBuffer.Append("\x1b[K");
            ScrBuffer.Append(row.ToString() + '\n');
            ScrBuffer.AppendEmpty();
        }
        
        Console.ResetColor();
    }
}