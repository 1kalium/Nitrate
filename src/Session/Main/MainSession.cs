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
        Console.CursorVisible = false;
        
        MainWindow topLevel = new()
        {
            Y = 1,
            Width = Console.WindowWidth,
            Height = Console.WindowHeight - 5
        };
        
        topLevel.SetColorAttr(ANSI.ColorFG.Magenta, ANSI.ColorBG.BrightBlack);

        BarTest bar1 = new() { Text = Settings.Version };
        BarTest bar2 = new() { Y = Console.WindowHeight - 1 };
        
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
            
            // Taken from Terminal.GUI
            // Layout - Views that need layout are measured and positioned (LayoutSubviews() is called)
            // Draw - Views that need drawing update the driver's back buffer (Draw() is called)
            // Write - The driver writes changed portions of the back buffer to the actual terminal
            // Cursor - The driver ensures the cursor is positioned correctly with appropriate visibility 
            RefreshScreen();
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
                Console.SetCursorPosition(0, 0);
                window.Render();
                drawn = true;
            }
        }
        
        if (drawn)
            ScrBuffer.Flush();
    }
}