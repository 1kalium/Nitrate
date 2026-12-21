using Nitrate.Main;

namespace Nitrate.Session.Main;

using static MainSession;

public class Editor : Window
{
    public Document Doc => MainSession.Doc;
    
    public Editor()
    {
        X = 0;
        Y = 1;
        Width = Console.WindowWidth;
        Height = Console.WindowHeight - 2;

        InputHandler.KeyPressed += OnKeyPressed;
        TextChanged += OnTextChanged;
        
        Doc.Buffer.GetBuffer.ForEach(s => Text += s + '\n');
    }

    protected override void OnTextChanged(object? sender, EventArgs e)
    {
        base.OnTextChanged(sender, e);
    }

    protected override void OnKeyPressed(object? sender, InputHandler.InputEventArgs e)
    {
    }
}