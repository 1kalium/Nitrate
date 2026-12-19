using Nitrate.Main.Windows;
using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Nitrate.Main;

public static class MainSession
{
    public static Document Doc;
    private static bool _debug = true;

    public static void StartSession(string[] args)
    {
        string file = Document.GetFileNameFromArgs(args);
        Doc = file.Length > 0 ? new Document(file) : new Document();

        // Create main application
        using IApplication app = Application.Create();
        app.Init();

        // The mouse is inherently disabled for simplified interaction handling
        app.Mouse.IsMouseDisabled = true;
        
        // Create toplevel window
        using MainWindow mainWindow = new();
        
        // Display a warning message (during release builds) for this phase of development
        if (!_debug)
            MessageBox.Query(app, 50, 50, "Usage Notice", Settings.Banner, "Use risky program (Press ENTER)");
        
        app.Run(mainWindow);
    }
}