using Nitrate.Session.Main;

namespace Nitrate.Main;

using static MainSession;


public abstract partial class WindowBase
{
    // public record struct Viewport(int X, int Y, int Width, int Height, int XOffset, int YOffset);

    public enum TextDirectionEnum
    {
        LeftToRight,
        RightToLeft,
    }

    public enum WindowMode
    {
        Viewing,
        Scrolling,
    }
    
    public int X = 0;
    public int Y = 0;
    public int Width = 1;
    public int Height = 1;
    public int XOffset = 0;
    public int YOffset = 0;
    public string? Text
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
    public TextDirectionEnum TextDirection = TextDirectionEnum.LeftToRight;
    public WindowMode CurrentMode = WindowMode.Viewing;

    // Meta
    public WindowBase? SuperWindow
    {
        get;
        set
        {
            field = value;
            SuperWindowChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    public List<WindowBase> SubWindows { get; } = [];
    
    /* Drawing functions */

    // TODO: Implement window offsets, maybe consolidate inner functionality into seperate functions.
    public void Render(bool renderSubWindows = true)
    {
        // DrawEventArgs e = new()
        // {
        //     Viewport = new Viewport
        //     {
        //         X = X,
        //         Y = Y,
        //         Width = Width,
        //         Height = Height,
        //         XOffset = XOffset,
        //         YOffset = YOffset
        //     }
        // };
        DrawingContent?.Invoke(this, EventArgs.Empty);
        RenderSubWindows(this);
    }

    protected void RenderSubWindows(WindowBase windowBase)
    {
        // Base case
        if (windowBase.SubWindows.Count == 0) return;

        foreach (WindowBase subwindow in windowBase.SubWindows)
        {
            subwindow.Render();
        }
    }
    
    /* Subview management */
    public void AddSubWindow(params WindowBase[] windows)
    {
        foreach (WindowBase window in windows)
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
