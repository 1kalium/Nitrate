using Nitrate.Main.Components;

namespace Nitrate.Main;

/// <summary>
/// Main window serves as a representation for the top level window within the program. This is where basic UI
/// Elements are set up.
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

        Bar bar = new();
        bar.AddSubWindow(new Label { X = 1, Text = "This is a label object" });

        string text2 = "This is also a label object, you have no idea how long ts took me to get right";
        bar.AddSubWindow(new Label { X = Console.WindowWidth - text2.Length, Text = text2 });
        
        AddSubWindow(bar);
    }
}