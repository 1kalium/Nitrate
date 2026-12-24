using System.Text;

namespace Nitrate.Main.Components;

public class TestInput : Bar
{
    private string _input = "";

    public TestInput()
    {
        X = 0;
        Y = Console.WindowHeight - 1;
        Text = "Enter your shit here!";

        InputHandler.KeyPressed += OnKeyPressed;
        TextChanged += OnTextChanged;
    }

    protected override void OnKeyPressed(object? sender, ConsoleKeyInfo key)
    {
        _input += key.KeyChar;
        Text = _input;
    }
}