namespace Nitrate.Main;

public abstract partial class WindowBase
{
    public event EventHandler? TextChanged;
    public event EventHandler? SuperWindowChanged;
    public event EventHandler? DrawingContent;

    /// <summary>
    /// Marks window object as ready for drawing
    /// </summary>
    public void SetNeedsDraw()
    {
        NeedsDraw = true;
    }

    /// <summary>
    /// Used for drawing custom content
    /// </summary>
    protected virtual void OnDrawingContent(object? sender, EventArgs e)
    {
    }

    /// <summary>
    /// NOTE: Assign InputHandler's KeyPressed event handler this function in order to register it!
    /// </summary>
    protected virtual void OnKeyPressed(object? sender, ConsoleKeyInfo key)
    {
    }

    /// <summary>
    /// Handles Text field changes
    /// </summary>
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