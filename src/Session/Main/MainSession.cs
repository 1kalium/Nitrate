using Nitrate.Main.Components;

namespace Nitrate.Main;

public static class MainSession
{
    public static Document Doc;
    public static DisplayBuffer ScrBuffer = new();
    public static Stack<WindowBase> WindowStack = new();
    public static WindowBase TopWindow => WindowStack.Peek();
    public static bool Running = true;

    // public static event EventHandler RefreshScreen;

    public static void StartSession(string[] args)
    {
        // Initialise stuff
        string file = Document.GetFileNameFromArgs(args);
        Doc = file.Length > 0 ? new Document(file) : new Document();
        
        // Cursor should be invisible by default to prevent flickering during drawing
        Console.CursorVisible = false;
        
        // MainWindow topLevel = new(0, 0, Console.WindowWidth, Console.WindowHeight);
        MainWindow topLevel = new(5, 5, 5, 5);
        topLevel.SetColor(ConsoleColor.Black, ConsoleColor.Magenta);

        BarTest barTest = new(0, 0, Console.WindowWidth, 1);

        // InputHandler.KeyPressed += OnKeyPressed;
        
        MainLoop();
    }

    private static void MainLoop()
    {
        while (Running)
        {
            // Handle Logic & event Handling here
            InputHandler.QueryInput();
            
            // Handle Drawing here
            RefreshScreen();
        }
    }

    private static void RefreshScreen()
    {
        Console.SetCursorPosition(0, 0);
        
        foreach (WindowBase window in WindowStack)
        {
            window.Render();
        }
        
        ScrBuffer.Flush();
    }
}