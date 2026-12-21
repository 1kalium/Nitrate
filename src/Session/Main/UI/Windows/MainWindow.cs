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
        Bar testWindow = new()
        {
            X = 0,
            Y = 1,
            Height = Console.WindowHeight - 2,
            Width = Console.WindowWidth,
            Text = "Hello world!\nYou can now use multi-lined text in windows\nYayyyy I'm getting so tired of coding ts :')",
        };
        testWindow.SetColorAttr(ANSI.ColorFG.BrightWhite, ANSI.ColorBG.Blue);

        Bar subWindow = new()
        {
            Y = 20,
            Text = "This is a bar",
        };

        Bar anotherSubWindow = new()
        {
            Y = 22,
            Text = "This is another bar",
        };
        
        testWindow.AddSubWindow(subWindow, anotherSubWindow);

        AddSubWindow(testWindow);
        
        // AddSubWindow(MainSession.EditorPane);
    }
}