namespace Nitrate;

using static SimpleModeCommands;
using static SimpleModeEvents;

/// <summary>
/// Simple/interactive mode is an ed-like interface that uses a simple command line setup and user input for text editing
/// </summary>
public static class SimpleModeSession
{
    public static Document Doc;
    public static bool Running = true;
    public static Clipboard SessionClipboard;
    public static SimpleModeCommandPrompt CommandPrompt;
    
    public static void StartSession(string[] args)
    {
        SessionClipboard = new Clipboard();
        CommandPrompt = new SimpleModeCommandPrompt();
        
        // Assume the last argument provided is the file provided to edit. If no file is provided, then 
        string file = "";
        
        if (args.Length > 0)
        {
            string getFile = args.Last();
            if (Path.Exists(getFile))
                file = getFile;
        }
        
        Doc = file.Length > 0 ? new Document(file) : new Document();
        
        Console.WriteLine($"{Settings.Version} (simple mode)");
        Console.WriteLine("Welcome!");
        Console.WriteLine("\nNOTICE: You are currently running a very early alpha build of the program. Many essential" +
                          " functions you may expect may be incomplete or buggy. Use at your own discretion");
        Console.WriteLine("NOTICE: Currently running in simple mode. A full user interface will be added in future builds.\n");

        // Assign event handler
        SessionClipboard.CBoardEventHandler += OnMessageEvent;
        Doc.DocEventHandler += OnMessageEvent;
    }
    
    /// <summary>
    ///  TODO: more modes will be added in the future, right now only input processign
    /// </summary>
    public static void MainLoop()
    {
        while (Running)
        {
            CommandPrompt.Query();
        }
    }
}