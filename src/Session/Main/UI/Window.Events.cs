namespace Nitrate.Main;

public abstract partial class Window
{
    public event EventHandler<InputHandler.InputEventArgs> KeyPressed;
    public event EventHandler TextChanged;
    public event EventHandler SuperWindowChanged;

    public void SetNeedsDraw()
    {
        NeedsDraw = true;
    }

    /// <summary>
    /// React to InputHandler key input event
    /// </summary>
    protected virtual void OnKeyPressed(object? sender, InputHandler.InputEventArgs e)
    {
    }

    protected virtual void OnTextChanged(object? sender, EventArgs e)
    {
        SetNeedsDraw();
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