using Nitrate.Main.Components;

namespace Nitrate.Main;

public static class MainSession
{
    public static Document Doc;
    public static DisplayBuffer ScrBuffer = new();
    public static Stack<WindowBase> WindowStack = new();
    public static WindowBase TopWindow => WindowStack.Peek();
    public static bool Running = true;
    
    public static void StartSession(string[] args)
    {
        // Initialise stuff
        string file = Document.GetFileNameFromArgs(args);
        Doc = file.Length > 0 ? new Document(file) : new Document();
        
        // Cursor should be invisible by default to prevent flickering during drawing
        
        MainWindow topLevel = new()
        {
            Y = 1,
            Width = Console.WindowWidth,
            Height = Console.WindowHeight - 2
        };
        
        BarTest bar1 = new() { Text = Settings.Version };
        BarTest bar2 = new() { Text = "NOTE: Currently, the program in TUI mode is completely unusable. Make no attempt to use it.", Y = Console.WindowHeight - 1 };
        bar2.SetColorAttr(ANSI.ColorFG.BrightRed, ANSI.ColorBG.Black);
        
        WindowStack.Push(topLevel);
        WindowStack.Push(bar1);
        WindowStack.Push(bar2);

        // InputHandler.KeyPressed += OnKeyPressed;
        
        MainLoop();
    }

    private static void MainLoop()
    {
        while (Running)
        {
            // Handle Logic & event Handling here
            // InputHandler.QueryInput();
            
            // Handle Drawing here
            
            /* Following steps are taken from Terminal.GUI */
            
            // Draw - Views that need drawing update the driver's back buffer (Draw() is called)
            RefreshScreen();
            
            // Cursor - The driver ensures the cursor is positioned correctly with appropriate visibility 
        }
    }

    private static void RefreshScreen()
    {
        
        bool drawn = false;
        
        // Render from the bottom up so we don't obscure items on the top of the stack
        foreach (WindowBase window in WindowStack.Reverse())
        {
            if (window.NeedsDraw)
            {
                Console.CursorVisible = false;
                Console.SetCursorPosition(0, 0);
                window.Render();
                drawn = true;
            }
        }

        if (drawn)
        {
            ScrBuffer.Flush();
            Console.CursorVisible = true;
        }
    }
}