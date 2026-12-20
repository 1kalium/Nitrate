using Nitrate.Main;

namespace Nitrate.Session.Main;

using static MainSession;

public class Editor : Window
{
    public Editor()
    {
        X = 0;
        Y = 1;
        Width = Console.WindowWidth;
        Height = Console.WindowHeight - 2;

        InputHandler.KeyPressed += OnKeyPressed;
        TextChanged += OnTextChanged;
    }

    private void UpdateText()
    {
    }

    protected override void OnKeyPressed(object? sender, InputHandler.InputEventArgs e)
    {
        Text += e.KeyInfo.KeyChar;
    }
}