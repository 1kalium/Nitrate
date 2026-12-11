namespace Nitrate;

using static SimpleModeSession;
using static SimpleModeUtils;

public static class SimpleModeCommands
{
    public record struct Command(string CommandName, string Args, string CommandDescription);
    
    public static readonly Dictionary<Command, Action<string []>> CommandMap = new()
    {
        {new Command("i", "", "Enter multi-line insert mode. To exit, just input a full stop character."), CommandBufferInsertLines},
        {new Command("ii", "", "Insert a single line from the current cursor position"), CommandBufferInsertOnce},
        {new Command("ir", "", "Replace the line and insert characters once"), CommandBufferInsertReplace},
        {new Command("a", "[N]", "Append a new line to the buffer from the current position"), CommandBufferAppendLine},
        {new Command("d", "[N]", "Delete at the current cursor position"), CommandBufferDelete},
        {new Command("dl", "", "Delete the contents of the current line"), CommandBufferDeleteLine},
        {new Command("de", "", "Delete everything to the end of the current line"), CommandBufferDeleteToEndOfLine},
        {new Command("ds", "", "Delete everything to the start of the current line"), CommandBufferDeleteToStartOfLine},
        {new Command("df", "", "Delete everything inside of the buffer"), CommandBufferDeleteEverything},
        {new Command("c", "", "Copy the contents of the line"), CommandBufferCopy},
        {new Command("x", "", "Cut the contents of the line"), CommandBufferCut},
        {new Command("v", "", "Paste the contents of the copied line"), CommandBufferPaste},
        {new Command("h", "[N]", "Move the editing cursor by one to the left"), CommandMoveCursorLeft},
        {new Command("l", "[N]", "Move the editing cursor by one to the right"), CommandMoveCursorRight},
        {new Command("k", "[N]", "Move the editing cursor by one up"), CommandMoveCursorUp},
        {new Command("j", "[N]", "Move the editing cursor by one down"), CommandMoveCursorDown},
        {new Command("hw", "[N]", "Move the editing cursor by [N] words to the left"), CommandMoveCursorLeftWords},
        {new Command("lw", "[N]", "Move the editing cursor by [N] words to the right"), CommandMoveCursorRightWords},
        {new Command("e", "", "Move the editing cursor to the end of the line"), CommandMoveCursorEnd},
        {new Command("s", "", "Move the editing cursor to the start of the line"), CommandMoveCursorHome},
        {new Command("g", "", "Move the editing cursor to a specific line"), CommandMoveCursorToLine},
        {new Command("p", "", "Print the editing cursor's position"), CommandPrintEditorCursorPos},
        {new Command("o", "[FILE]", "Open a file for editing"), CommandDocumentOpenFile},
        {new Command("w", "[FILE]", "Save the opened file"), CommandDocumentSaveFile},
        {new Command("n", "", "Create a new document (does not create a tab at this time)"), CommandDocumentCreate},
        {new Command("q", "'force' or 'f' (quit without saving)", "Quit the program (does not save the file at this time)"), CommandQuit},
        {new Command("!", "", "Show info about file"), CommandDocInfo},
        {new Command("/", "", "List all the lines within the file"), CommandDocPrint},
        {new Command("?", "", "Display this help menu"), CommandHelp},
    };
    
    /* COMMANDS IMPLEMENTATION
     * Note: Commands must be in the specified order in which they are created in the command map
     */
    
    /// <summary>
    /// Adapted the command to an ed-like input interface
    /// </summary>
    public static void CommandBufferInsertLines(string[] args)
    {
        List<string> inputBuffer = [];
        string input;

        // Query user input
        while ((input = Console.ReadLine()) != ".")
        {
            inputBuffer.Add(input);
        }

        for (int i = 0; i < inputBuffer.Count; ++i)
        {
            Doc.Buffer.Insert(inputBuffer[i]);
            if (i < inputBuffer.Count - 1)
                Doc.Buffer.AppendLine();
        }
    }

    // Equivalent to the previous v0.1 insert command.
    public static void CommandBufferInsertOnce(string[] args)
    {
        string input = Console.ReadLine();
        Doc.Buffer.Insert(input);
    }

    public static void CommandBufferInsertReplace(string[] args)
    {
        Doc.Buffer.EraseLine();
        CommandBufferInsertOnce(args);
    }
    
    public static void CommandBufferAppendLine(string[] args)
    {
        if (args.Length > 0)
            Doc.Buffer.AppendLine(CommandPrompt.ParseInt(args.First()));
        else
            Doc.Buffer.AppendLine();
    }

    public static void CommandBufferDelete(string[] args)
    {
        if (args.Length > 0)
            Doc.Buffer.Delete(CommandPrompt.ParseInt(args.First()));
        else
            Doc.Buffer.Delete();
    }

    [Obsolete]
    public static void CommandBufferDeleteAmount(string[] args)
    {
        int amount = QueryIntegerInput("Enter the specified amount of times to delete characters", true);
        Doc.Buffer.Delete(amount);
    }

    public static void CommandBufferDeleteLine(string[] args)
    {
        Doc.Buffer.EraseLine();
        Doc.Buffer.Delete();
    }

    public static void CommandBufferDeleteToEndOfLine(string[] args)
    {
        Doc.Buffer.DeleteToEndOfLine();
    }
    
    public static void CommandBufferDeleteToStartOfLine(string[] args)
    {
        Doc.Buffer.DeleteToStartOfLine();
    }

    public static void CommandBufferDeleteEverything(string [] args)
    {
        bool confirmReset = QueryYnInput("Are you sure you want to delete everything within the buffer?");
        
        if (confirmReset)
            Doc.Buffer.Reset();
    }

    public static void CommandBufferCopy(string[] args)
    {
        SessionSimpleModeClipboard.Copy(Doc.Buffer.GetCurrentLine());
    }

    public static void CommandBufferCut(string[] args)
    {
        SessionSimpleModeClipboard.Copy(Doc.Buffer.GetCurrentLine());
        Doc.Buffer.EraseLine();
        Doc.Buffer.Delete();
    }

    public static void CommandBufferPaste(string[] args)
    {
        Doc.Buffer.Insert(SessionSimpleModeClipboard.Paste());
    }

    public static void CommandMoveCursorLeft(string[] args)
    {
        if (args.Length > 0)
            Doc.Buffer.Cursor.Left(CommandPrompt.ParseInt(args.First()));
        else
            Doc.Buffer.Cursor.Left();
    }
    
    public static void CommandMoveCursorRight(string[] args)
    {
        if (args.Length > 0)
            Doc.Buffer.Cursor.Right(CommandPrompt.ParseInt(args.First()));
        else
            Doc.Buffer.Cursor.Right();
    }
    
    public static void CommandMoveCursorUp(string[] args)
    {
        if (args.Length > 0)
            Doc.Buffer.Cursor.Up(CommandPrompt.ParseInt(args.First()));
        else
            Doc.Buffer.Cursor.Up();
    }
    
    public static void CommandMoveCursorDown(string[] args)
    {
        if (args.Length > 0)
            Doc.Buffer.Cursor.Down(CommandPrompt.ParseInt(args.First()));
        else
            Doc.Buffer.Cursor.Down();
    }

    public static void CommandMoveCursorLeftWords(string[] args)
    {
        if (args.Length > 0)
            Doc.Buffer.Cursor.JumpToPreviousWord(CommandPrompt.ParseInt(args.First()));
        else
            Doc.Buffer.Cursor.JumpToPreviousWord();
    }

    public static void CommandMoveCursorRightWords(string[] args)
    {
        if (args.Length > 0)
            Doc.Buffer.Cursor.JumpToNextWord(CommandPrompt.ParseInt(args.First()));
        else
            Doc.Buffer.Cursor.JumpToNextWord();
    }

    public static void CommandMoveCursorEnd(string[] args)
    {
        Doc.Buffer.Cursor.End();
    }
    
    public static void CommandMoveCursorHome(string[] args)
    {
        Doc.Buffer.Cursor.Home();
    }

    public static void CommandMoveCursorToLine(string[] args)
    {
        if (args.Length > 0)
        {
            Doc.Buffer.Cursor.GotoLine(CommandPrompt.ParseInt(args.First()));
            return;
        }
       
        int lineNumber = QueryIntegerInput("Enter line number to go to", true);
        Doc.Buffer.Cursor.GotoLine(lineNumber);
    }

    public static void CommandPrintEditorCursorPos(string[] args)
    {
        int x = Doc.Buffer.Cursor.X + 1;
        int y = Doc.Buffer.Cursor.Y + 1;
        
        Console.WriteLine($"Ln {y}, Col {y}");
    }

    public static void CommandDocumentOpenFile(string[] args)
    {
        string path = args.Length > 0 ? args.First() : QueryInput("Enter the file name and/or path to load");
        Doc.LoadFile(path);
    }
    
    public static void CommandDocumentSaveFile(string[] args)
    {
        string fileName;
        
        // Check if the file is already loaded
        if (args.Length > 0)
            fileName = args.First();
        else if (!Doc.FileLoaded)
            fileName = QueryInput("Enter a name for the new file: ");
        else
            fileName = Doc.FileName;
        
        // Overwrite file option
        if (File.Exists(fileName) && !Doc.FileLoaded)
        {
            bool overwrite = QueryYnInput("File with that name already exists. Overwrite anyway?");
            if (!overwrite) return;
        }
        
        Doc.SetFileProperties(fileName);
        Doc.SaveFile();
    }

    public static void CommandDocumentCreate(string[] args)
    {
        if (Doc.Modified)
        {
            bool saveFile = QueryYnInput("File has not yet been saved. Do you want to save it?");
            if (saveFile)
            {
                // Nullify any extraneous arguments
                args = [];
                CommandDocumentSaveFile(args);
            }
        }
        
        Doc = null;
        Doc = new Document();
        Doc.DocEventHandler += SimpleModeEvents.OnMessageEvent;
    }

    public static void CommandQuit(string[] args)
    {
        if (args.Length > 0 && (args.First() == "force" || args.First() == "f"))
        {
            Running = false;
            return;
        }
        
        if (Doc.Modified)
        {
            bool saveFile = QueryYnInput("File has not yet been saved. Do you want to save it?");
            if (saveFile)
            {
                CommandDocumentSaveFile(args);
                return;
            }
        }
        Running = false;
    }
    
    public static void CommandDocInfo(string[] args)
    {
        Console.WriteLine($"\"{Doc.FileName}\"");
        Console.WriteLine($"Len: {Doc.Buffer.LineCount}");
        
        string status = Doc.Modified ? "Modified" : "Open";
        Console.WriteLine($"Status: {status}");
    }

    public static void CommandDocPrint(string[] args)
    {
        // Amount of bars '=' to print before printing the file name.
        const int headingBarWidth = 5;
        // Amount of space to put before and after the file name.
        const int headingPadding = 2;
        /* The amount of space taken up from the file name, and padding to the sides, to match the bottom bar's width.
        with the header.*/
        int headingSpaceTaken = headingBarWidth * 2 + headingPadding * 2 + Doc.FileName.Length;

        
        // Print top header
        Console.WriteLine();
        
        Console.Write(new string('=', headingBarWidth));
        Console.Write(new string(' ', headingPadding));
        Console.Write(Doc.FileName);
        Console.Write(new string(' ', headingPadding));
        Console.Write(new string('=', headingBarWidth));

        Console.WriteLine();
        
        // Print lines
        for (int i = 0; i < Doc.Buffer.LineCount; ++i)
        {
            PrintDocLine(i, false);
        }
        
        // Print bottom header
        Console.Write(new string('=', headingSpaceTaken));
        
        Console.WriteLine("\n");
    }
    
    public static void CommandHelp(string[] args)
    {
        Console.WriteLine("\nCommands list:\n");
        
        foreach (var command in CommandMap)
        {
            Console.WriteLine($"{command.Key.CommandName}");
            Console.WriteLine($"    ARGS: ({command.Key.Args}), {command.Key.CommandDescription}");
        }
        Console.WriteLine();
    }
}