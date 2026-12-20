namespace Nitrate.Main;

public abstract partial class Window
{
    public event EventHandler? TextChanged;
    public event EventHandler? SuperWindowChanged;

    protected virtual void OnTextChanged(object? sender, EventArgs e)
    {
    }

    /// <summary>
    /// When attributes of the Super (parent) change such as colour, cascade changes to it's children
    /// </summary>
    protected virtual void OnSuperWindowChanged(object? sender, EventArgs e)
    {
        if (SuperWindow == null)
            return;
        
        SetColorAttr(SuperWindow.ColorForeground, SuperWindow.ColorBackground);
    }
}