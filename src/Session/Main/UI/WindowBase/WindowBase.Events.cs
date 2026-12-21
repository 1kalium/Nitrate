namespace Nitrate.Main;

public abstract partial class WindowBase
{
    public event EventHandler<InputHandler.InputEventArgs>? KeyPressed;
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
    /// Used for handling any user input that enters the window
    /// </summary>
    protected virtual void OnKeyPressed(object? sender, InputHandler.InputEventArgs e)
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