namespace Nitrate.Main;

public abstract partial class Window
{
    public event EventHandler? TextChanged;
    public event EventHandler? SuperWindowChanged;

    protected virtual void OnTextChanged()
    {
    }

    /// <summary>
    /// Copy superwindow attributes to the subwindow upon superview being assigned, or changing
    /// </summary>
    protected virtual void OnSuperWindowChanged()
    {
        if (SuperWindow == null)
            return;
        
        SetColorAttr(SuperWindow.ColorForeground, SuperWindow.ColorBackground);
    }
}