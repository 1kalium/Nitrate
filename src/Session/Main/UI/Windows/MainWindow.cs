using Nitrate.Main.Components;
using Nitrate.Session.Main;

namespace Nitrate.Main;

/// <summary>
/// Main window serves as a representation for the top level window within the program. This is where basic UI
/// Elements are set up.
/// </summary>
public class MainWindow : WindowBase
{
    public MainWindow()
    {
        EditorTopBar topBar = new();

        // Bar testWindow = new()
        // {
        //     X = 0,
        //     Y = 1,
        //     Height = Console.WindowHeight - 2,
        //     Width = Console.WindowWidth,
        //     Text = "Hello world!\nYou can now use multi-lined text in windows\nYayyyy I'm getting so tired of coding ts :')",
        // };
        // testWindow.SetColorAttr(ANSI.ColorFG.BrightWhite, ANSI.ColorBG.Blue);


        // TestInput testInput = new();

        // testWindow.AddSubWindow(testInput);

        // AddSubWindow(testInput);

        TestInput testInput = new() { Y = Console.WindowHeight - 1, Text = "HEY ASSHOLE! TYPE HERE! " };

        AddSubWindow(topBar, MainSession.EditorPane, testInput);
    }
}