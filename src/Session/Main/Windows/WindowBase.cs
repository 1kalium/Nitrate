using Nitrate.Session.Main;

namespace Nitrate.Main;

using static MainSession;

public abstract class WindowBase
{
    public int X = 0;
    public int Y = 0;
    public int Width = 1;
    public int Height = 1;
    public int XOffset = 0;
    public int YOffset = 0;
    public string Text = "";
    public bool NeedsDraw = true;
    private ANSI.ColorFG _colorForeground = ANSI.ColorFG.White;
    private ANSI.ColorBG _colorBackground = ANSI.ColorBG.Black;
    public List<WindowBase> SubWindows { get; private set; } = new();
    
    public event EventHandler? TextChanged;

    public WindowBase()
    {
    }
    
    /* Event handling */
    
    /* Drawing functions */

    public void Render()
    {
        for (int line = 0; line < Height; ++line)
        {
            ScrBuffer.Append(ANSI.SetCursorPos(Y + line, X));
            ScrBuffer.Append(ANSI.EraseLine());
            
            WriteColorToDispBuffer();

            for (int row = 0; row < Width; ++row)
            {
                // Print text only on the first line
                if (line == 0 && row < Math.Min(Text.Length, Width))
                    ScrBuffer.Append(Text[row]);
                else
                    ScrBuffer.Append(' ');
            }
            
            if (line < Height - 1)
                ScrBuffer.AppendEmpty();
            
            ScrBuffer.Append(ANSI.ResetConsoleColor());;
        }

        NeedsDraw = false;
        
        RenderSubWindows(this);
    }

    private void RenderSubWindows(WindowBase window)
    {
        // Base case
        if (window.SubWindows.Count == 0) return;

        foreach (WindowBase subwindow in window.SubWindows)
        {
            subwindow.Render();
        }
    }
    
    /* Subview management */
    public void AddSubWindow(params WindowBase[] windows)
    {
        foreach (WindowBase window in windows)
        {
            SubWindows.Add(window);
        }
    }
    
    /* ATTRIBUTES */
    
    /// <summary>
    /// Sets foreground only
    /// </summary>
    public void SetColorAttr(ANSI.ColorFG foreground)
    {
        _colorForeground = foreground;
    }

    public void SetColorAttr(ANSI.ColorFG fg, ANSI.ColorBG background)
    {
        _colorForeground = fg;
        _colorBackground = background;
    }

    public void ResetColorAttr()
    {
        _colorForeground = ANSI.ColorFG.White;
        _colorBackground = ANSI.ColorBG.Black;
    }
    
    protected void WriteColorToDispBuffer()
    {
        ScrBuffer.Append($"\x1b[{(int)_colorBackground};{(int)_colorForeground}m");
    }
}