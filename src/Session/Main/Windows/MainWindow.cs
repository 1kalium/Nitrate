using Nitrate.Main.Components;

namespace Nitrate.Main;

/// <summary>
/// Main window serves as the main display for content such as menu bars and the editor itself.
/// </summary>
public class MainWindow : WindowBase
{
    public MainWindow()
    {
        BarTest topBar = new() { Text = Settings.Version };
        BarTest bottomBar = new() { Text = "Untitled.txt (placeholder)", Y = Console.WindowHeight - 1 };
        
        AddSubWindow(topBar, bottomBar);
    }
}