using Nitrate.Session.Main;

namespace Nitrate.Main;

using static MainSession;

public abstract partial class Window
{
    public int X = 0;
    public int Y = 0;
    public int Width = 1;
    public int Height = 1;
    public int XOffset = 0;
    public int YOffset = 0;
    public string Text
    {
        get;
        set
        {
            field = value;
            TextChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public bool NeedsDraw = true;
    public ANSI.ColorFG ColorForeground { get; internal set; }
    public ANSI.ColorBG ColorBackground { get; internal set; }

    // Meta
    public Window? SuperWindow
    {
        get;
        set
        {
            field = value;
            SuperWindowChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public List<Window> SubWindows { get; private set; } = new();
    
    public Window()
    {
    }
    
    /* Drawing functions */

    // TODO: Render sub-elements relative to the superwindow
    public void Render(bool renderSubWindows = true)
    {
        // If Superview is null, we assume this is the toplevel window. In that case, render any subviews
        if (SuperWindow == null)
        {
            NeedsDraw = false;
            RenderSubWindows(this);
            return;
        }
        
        for (int line = 0; line < Height; ++line)
        {
            ScrBuffer.Append(ANSI.SetCursorPos(Y + line, X));
            
            WriteColorToDispBuffer();

            for (int row = 0; row < Width; ++row)
            {
                // Print text only on the first line
                if (Text != null && line == 0 && row < Math.Min(Text.Length, Width))
                    ScrBuffer.Append(Text[row]);
                else
                    ScrBuffer.Append(' ');
            }
            
            if (line < Height - 1)
                ScrBuffer.AppendEmpty();
            
            ScrBuffer.Append(ANSI.ResetConsoleColor());;
        }
        
        NeedsDraw = false;

        if (renderSubWindows)
            RenderSubWindows(this);
    }

    private void RenderSubWindows(Window window)
    {
        // Base case
        if (window.SubWindows.Count == 0) return;

        foreach (Window subwindow in window.SubWindows)
        {
            subwindow.Render();
        }
    }
    
    /* Subview management */
    public void AddSubWindow(params Window[] windows)
    {
        foreach (Window window in windows)
        {
            window.SuperWindow = this;
            SubWindows.Add(window);
        }
    }
    
    /* ATTRIBUTES */
    
    /// <summary>
    /// Sets foreground only
    /// </summary>
    public void SetColorAttr(ANSI.ColorFG foreground)
    {
        ColorForeground = foreground;
    }

    public void SetColorAttr(ANSI.ColorFG fg, ANSI.ColorBG background)
    {
        ColorForeground = fg;
        ColorBackground = background;
    }

    /// <summary>
    /// Reset the color attributes back to the default white/black configuration
    /// </summary>
    public void ResetColorAttr()
    {
        ColorForeground = ANSI.ColorFG.White;
        ColorBackground = ANSI.ColorBG.Black;
    }
    
    protected void WriteColorToDispBuffer()
    {
        ScrBuffer.Append($"\x1b[{(int)ColorForeground};{(int)ColorBackground}m");
    }
}
