using Nitrate.Main;

namespace Nitrate.Session.Main;

using static MainSession;

public class Editor : Window
{
    public Document Doc => MainSession.Doc;
    
    public Editor()
    {
        InputHandler.KeyPressed += OnKeyPressed;
        TextChanged += OnTextChanged;
        
        // Assign buffer event handlers 
        Doc.Buffer.BufferModified += OnBufferModified;
        UpdateText();
    }

    private void UpdateText()
    {
        // for (int i = 0; i < Doc.Buffer.LineCount - 1; ++i)
        // {
        //     Text += Doc.Buffer.GetLine(i) + '\n';
        // }
        // Text += Doc.Buffer.GetLine(Doc.Buffer.LineCount);
    }
    
    /* EVENTS */

    protected void OnBufferModified(object? sender, EventArgs e)
    {
        // UpdateText();
    }

    protected override void OnTextChanged(object? sender, EventArgs e)
    {
        base.OnTextChanged(sender, e);
    }

    protected override void OnKeyPressed(object? sender, InputHandler.InputEventArgs e)
    {
        Text = e.KeyInfo.Key.ToString();
    }
}