namespace Nitrate.Main.Components;

using static MainSession;

public class Label : Window
{
    public Label()
    {
        TextChanged += OnTextChanged;
    }

    protected override void OnTextChanged(object? sender, EventArgs e)
    {
        base.OnTextChanged(sender, e);
        Width = Text.Length;
    }
}