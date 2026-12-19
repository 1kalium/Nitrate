using System.Drawing;
using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Nitrate.Main.Windows;

using static MainSession;

public class EditorPane : View
{
    public EditorPane()
    {
    }

    protected override bool OnDrawingContent(DrawContext? context)
    {
        base.OnDrawingContent(context);

        Size contentSize = GetContentSize();

        int col = 0;
        for (int row = 0; row < contentSize.Height; ++row)
        {
            Move(col, row);
            string line = "";
            
            if (row < Doc.Buffer.LineCount - 1)
                line = Doc.Buffer.GetLine(row);

            // Add a ~ if the line is empty
            if (line == "")
            {
                AddRune('~');
                continue;
            }
            
            for (col = 0; col < contentSize.Width; ++col)
            {
                if (col < Math.Min(contentSize.Width, line.Length))
                {
                    AddRune(line[col]);
                }
            }
        }
        
        return true;
    }
}