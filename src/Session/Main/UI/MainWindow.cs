using Nitrate.Main.Components;
using Nitrate.Session.Main;

namespace Nitrate.Main;

/// <summary>
/// Main window serves as a representation for the top level window within the program. This is where basic UI
/// Elements are set up.
/// </summary>
public class MainWindow : Window
{
    public MainWindow()
    {
        Bar testWindow = new()
        {
            X = 1,
            Y = 1,
            Height = 5,
            Width = 10,
            Text = "Hello\nworld!\nThis\nexceeeeeeeeeeeds\nThe\nActual\nDocument!",
        };
        testWindow.SetColorAttr(ANSI.ColorFG.BrightWhite, ANSI.ColorBG.Blue);
        AddSubWindow(testWindow);
        // Bar topbar = new();
        // topbar.AddSubWindow(new Label { X = 1, Text = Settings.Version });
        //
        // string text2 = "Ln x / Col x / 100%";
        // topbar.AddSubWindow(new Label { X = Console.WindowWidth - text2.Length - 1, Text = text2 });
        //
        // Bar bottomBar = new() { Y = Console.WindowHeight - 1 };
        // bottomBar.AddSubWindow(new Label { X = 1, Y = bottomBar.Y, Text = "Untitled (placeholder)" });
        //
        // string bottomText2 = "FileSize: 69,420 Bytes";
        // bottomBar.AddSubWindow(new Label { X = Console.WindowWidth - bottomText2.Length - 1, Y = bottomBar.Y, Text = bottomText2 });
        // EditorTopBar topBar = new();
        //
        // AddSubWindow(topBar, MainSession.EditorPane);
    }
}