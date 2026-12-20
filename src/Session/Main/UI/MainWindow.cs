using Nitrate.Main.Components;

namespace Nitrate.Main;

/// <summary>
/// Main window serves as the main display for content such as menu bars and the editor itself.
/// </summary>
public class MainWindow : Window
{
    public MainWindow()
    {
        // BarTest topBar = new();
        // topBar.AddSubWindow(new Label
        // {
        //     X = 0,
        //     Y = 0,
        //     Text = "Hello, world!"
        // });
        
        // BarTest bottomBar = new();

        BarTest testBar = new();
        testBar.AddSubWindow(new Label { Text = "Hello, world!" });
        
        AddSubWindow(testBar);
        // AddSubWindow(topBar, bottomBar);
    }
}