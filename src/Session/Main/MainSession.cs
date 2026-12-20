using Nitrate.Main.Components;

namespace Nitrate.Main;

public static class MainSession
{
    public static Document Doc;
    public static DisplayBuffer ScrBuffer = new();
    public static Stack<Window> WindowStack = new();
    public static Window TopWindow => WindowStack.Peek();
    private static Queue<Window> _windowRenderQueue = [];
    public static bool Running = true;
    
    public static void StartSession(string[] args)
    {
        // Initialise stuff
        string file = Document.GetFileNameFromArgs(args);
        Doc = file.Length > 0 ? new Document(file) : new Document();
        
        // Cursor should be invisible by default to prevent flickering during drawing
        
        MainWindow topLevel = new()
        {
            Width = Console.WindowWidth,
            Height = Console.WindowHeight - 1
        };
        
        WindowStack.Push(topLevel);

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

    private static void _checkSubWindowsNeedDrawing(Window window)
    {
        if (window.SubWindows.Count == 0) return;
        
        foreach (Window subWindow in window.SubWindows)
        {
            if (subWindow.NeedsDraw)
            {
                _windowRenderQueue.Enqueue(subWindow);
            }
            _checkSubWindowsNeedDrawing(subWindow);
        }
    }

    private static void RefreshScreen()
    {
        bool drawn = false;
    
        // if (HasWindowSizeChanged())
        //     drawn = true;
        
        // Recursively search through subwindows and collect windows that require rendering from the bottom up.
        foreach (Window window in WindowStack.Reverse())
        {
            _checkSubWindowsNeedDrawing(window);
        }

        // Render any collected windows
        foreach (Window window in _windowRenderQueue)
        {
            Console.CursorVisible = false;
            Console.SetCursorPosition(0, 0);
            window.Render();
            drawn = true;
        }

        if (!drawn) return;
        
        _windowRenderQueue = [];  // Empty queue for the next rendering pass
        ScrBuffer.Flush();
        Console.CursorVisible = true;
    }

    // private static bool HasWindowSizeChanged()
    // {
    //     if (PreviousWindowWidth != Console.WindowWidth || PreviousWindowHeight != Console.WindowHeight)
    //     {
    //         PreviousWindowWidth = Console.WindowWidth;
    //         PreviousWindowHeight = Console.WindowHeight;
    //         WindowSizeChanged?.Invoke(typeof(MainSession), EventArgs.Empty);
    //         return true;
    //     }
    //
    //     return false;
    // }
}