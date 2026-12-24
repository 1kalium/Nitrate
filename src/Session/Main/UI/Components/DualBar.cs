namespace Nitrate.Main.Components;

/// <summary>
/// Displays two labels on each side of the bar.
/// </summary>
public abstract class DualBar : Bar
{
    protected Label LeftLabel { get; set; }
    protected Label RightLabel { get; set; }
    // protected bool DisableLeftLabel { get; set; }
    // protected bool DisableRightLabel { get; set; }
    protected abstract void UpdateLeftLabel(string contents);
    protected abstract void UpdateRightLabel(string contents);
}