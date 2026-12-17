using Nitrate.Main.Components;

namespace Nitrate.Main;

/// <summary>
/// Main window serves as the main display for content such as menu bars and the editor itself.
/// </summary>
public class MainWindow : WindowBase
{
    public MainWindow()
    {
        // BarTest barTest = new();
        //
        // Label testLabel = new()
        // {
        //     Text = "Hello, world!"
        // };
        //
        // barTest.AddSubWindow(testLabel);
        Text = "Hello, world!";

        // AddSubWindow(barTest);
    }
}