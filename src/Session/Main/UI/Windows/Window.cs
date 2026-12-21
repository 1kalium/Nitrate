namespace Nitrate.Main;

using static MainSession;

/// <summary>
/// Window is a text-based display that shows text within it's viewport region
/// </summary>
public class Window : WindowBase
{
    public Window()
    {
        DrawingContent += OnDrawingContent;
    }

    protected override void OnDrawingContent(object? sender, EventArgs e)
    {
        // If Superview is null, we assume this is the toplevel window. In that case, render any subviews
        if (SuperWindow == null)
        {
            NeedsDraw = false;
            RenderSubWindows(this);
            return;
        }
        
        // Get amount of lines within the text string to determine how many lines to print
        string[]? textAsLines;
        try
        {
            textAsLines = Text?.Split('\n');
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
                if (!textHasBeenDrawn && textAsLines is not [] && line < textAsLines?.Length)
                {
                    DrawTextLine(line, row, textAsLines, out row);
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
    }

    private void DrawTextLine(int line, int row, string[] textAsLines, out int newRow)
    {
        string textToPrint = textAsLines[line][..Math.Min(textAsLines[line].Length, Width)];
        ScrBuffer.Append(textToPrint);
        newRow = row + textToPrint.Length - row;
    }
}