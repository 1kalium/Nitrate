using Nitrate.Main;

namespace Nitrate.Session.Main;

public class EditorPane : Window
{
    public EditorPane()
    {
        X = 0;
        Y = 1;
        Width = Console.WindowWidth;
        Height = Console.WindowHeight - 2;

        InputHandler.KeyPressed += OnKeyPressed;
        TextChanged += OnTextChanged;
    }

    protected override void OnKeyPressed(object? sender, InputHandler.InputEventArgs e)
    {
        Text += e.KeyInfo.KeyChar;
    }

    protected override void OnTextChanged(object? sender, EventArgs e)
    {
        SetNeedsDraw();
    }
}