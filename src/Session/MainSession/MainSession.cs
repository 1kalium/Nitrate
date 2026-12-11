using Terminal.Gui.App;
using Terminal.Gui.Drawing;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Nitrate;

public static class MainSession
{
    public static IApplication Session;
    public static MainWindow TopLevel;
    public static Document Doc;
    public static bool Running = true;

    public static void StartSession(string[] args)
    {
        string file = "";
        
        if (args.Length > 0)
        {
            string getFile = args.Last();
            if (Path.Exists(getFile))
                file = getFile;
        }

        Doc = file.Length > 0 ? new Document(file) : new Document();

        // Session initialisation
        Session = Application.Create();
        Session.Init();

        TopLevel = new MainWindow();
        
        // Session pre-configuration
        Session.Mouse.IsMouseDisabled = true;
        
        Session.Run(TopLevel);
        
        // Session termination
        TopLevel.Dispose();
        Session.Dispose();
    }
}