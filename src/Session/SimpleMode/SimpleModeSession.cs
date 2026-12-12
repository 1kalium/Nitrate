namespace Nitrate;

using static SimpleModeEvents;

/// <summary>
/// Simple/interactive mode is an ed-like interface that uses a simple command line setup and user input for text editing
/// </summary>
public static class SimpleModeSession
{
    public static Document Doc;
    public static bool Running = true;
    public static SimpleModeClipboard SessionClipboard;
    public static SimpleModeCommandPrompt CommandPrompt;
    
    public static void StartSession(string[] args)
    {
        SessionClipboard = new SimpleModeClipboard();
        CommandPrompt = new SimpleModeCommandPrompt();
        
        string file = "";
        
        if (args.Length > 0)
        {
            // Assume the last argument provided is the file provided to edit.
            string getFile = args.Last();
            if (Path.Exists(getFile))
                file = getFile;
        }
        
        Doc = file.Length > 0 ? new Document(file) : new Document();
        
        // Prevent CTRL+C fucking everything up
        // Console.TreatControlCAsInput = true;
        
        Console.WriteLine($"{Settings.Version} (simple mode)");
        Console.WriteLine(new string('-', Console.WindowWidth));
        Console.WriteLine("Welcome!");
        Console.WriteLine("\nNOTICE: You are currently running a very early alpha build of the program. Many essential" +
                          " functions you may expect may be incomplete or buggy. Use at your own discretion\n");
        // Console.WriteLine("NOTICE: Currently running in simple mode. A full user interface will be added in future builds.\n");

        // Assign event handler
        SessionClipboard.CBoardEventHandler += OnMessageEvent;
        Doc.DocEventHandler += OnMessageEvent;

        MainLoop();  // There was honestly no need to make the MainLoop public since I could've just put it here lol.
    }
    
    private static void MainLoop()
    {
        while (Running)
        {
            CommandPrompt.Query();
        }
    }
}