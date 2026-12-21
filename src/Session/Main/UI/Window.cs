using Nitrate.Session.Main;

namespace Nitrate.Main;

using static MainSession;

public abstract partial class Window
{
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
    public TextDirectionEnum TextDirection = TextDirectionEnum.LeftToRight;
    public WindowMode CurrentMode = WindowMode.Viewing;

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
    public List<Window> SubWindows { get; } = [];

    public Window()
    {
    }
    
    /* Drawing functions */

    // TODO: Implement window offsets, maybe consolidate inner functionality into seperate functions.
    public void Render(bool renderSubWindows = true)
    {
        // If Superview is null, we assume this is the toplevel window. In that case, render any subviews
        if (SuperWindow == null)
        {
            NeedsDraw = false;
            RenderSubWindows(this);
            return;
        }
        
        // Get amount of lines within the text string to determine how many lines to print
        string[] textAsLines;
        try
        {
            textAsLines = Text.Split('\n');
        }
        catch (NullReferenceException)
        {
            textAsLines = [];
        }
        
        for (int line = 0; line < Height; ++line)
        {
            ScrBuffer.Append(ANSI.SetCursorPos(Y + line, X));
            bool textHasBeenDrawn = false;
            
            WriteColorToDispBuffer();
            
            for (int row = 0; row < Width; ++row)
            {
                /* Print any text on the line and clamp the length according to the window's width. Afterwards, jump
                the row variable to the end of the text and fill any remaining space */
                if (!textHasBeenDrawn && textAsLines is not [] && line < textAsLines.Length)
                {
                    DrawLine(line, row, textAsLines, out row);
                    textHasBeenDrawn = true;

                    if (row >= Width)
                        continue;
                }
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

    private void DrawLine(int line, int row, string[] textAsLines, out int newRow)
    {
        string textToPrint = textAsLines[line][..Math.Min(textAsLines[line].Length, Width)];
        ScrBuffer.Append(textToPrint);
        newRow = row + textToPrint.Length - row;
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
