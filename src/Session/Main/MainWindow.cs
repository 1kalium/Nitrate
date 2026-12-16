namespace Nitrate.Main;

/// <summary>
/// Main window serves as the main display for content such as menu bars and the editor itself.
/// </summary>
public class MainWindow : WindowBase
{
    public MainWindow(int x, int y, int width, int height)
        : base(x, y, width, height)
    {
        Body = "Hello, world!";
    }
}