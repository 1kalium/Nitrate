namespace Nitrate.Main.Components;

using static MainSession;

public class Label : Window
{
    public Label()
    {
    }

    protected override void OnTextChanged()
    {
        base.OnTextChanged();
        Width = Text.Length;
    }
}