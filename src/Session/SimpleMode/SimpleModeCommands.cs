namespace Nitrate;

using static SimpleModeSession;
using static SimpleModeUtils;

public class SimpleModeCommands
{
    public record Command(string CommandName, string CommandDescription);

    private static readonly Dictionary<Command, Action> _commandMap = new()
    {
        {new Command("i", "Insert at the current cursor position"), CommandBufferInsert},
        {new Command("a", "Append a new line at the current position"), CommandBufferAppendLine},
        {new Command("d", "Delete at the current cursor position"), CommandBufferDelete},
        {new Command("da", "Delete a specified amount of characters at the current position"), CommandBufferDeleteAmount},
        {new Command("dl", "Delete the contents of the current line"), CommandBufferDeleteLine},
        {new Command("de", "Delete everything to the end of the current line"), CommandBufferDeleteToEndOfLine},
        {new Command("ds", "Delete everything to the start of the current line"), CommandBufferDeleteToStartOfLine},
        {new Command("c", "Copy the contents of the line"), CommandBufferCopy},
        {new Command("x", "Cut the contents of the line"), CommandBufferCut},
        {new Command("v", "Paste the contents of the copied line"), CommandBufferPaste},
        {new Command("h", "Move the editing cursor by one to the left"), CommandMoveCursorLeft},
        {new Command("l", "Move the editing cursor by one to the right"), CommandMoveCursorRight},
        {new Command("k", "Move the editing cursor by one up"), CommandMoveCursorUp},
        {new Command("j", "Move the editing cursor by one down"), CommandMoveCursorDown},
        {new Command("e", "Move the editing cursor to the end of the line"), CommandMoveCursorEnd},
        {new Command("s", "Move the editing cursor to the start of the line"), CommandMoveCursorHome},
        {new Command("g", "Move the editing cursor to a specific line"), CommandMoveCursorToLine},
        {new Command("p", "Print the editing cursor's position"), CommandPrintEditorCursorPos},
        {new Command("o", "Open a file for editing"), CommandDocumentOpenFile},
        {new Command("w", "Save the opened file"), CommandDocumentSaveFile},
        {new Command("q", "Quit the program (does not save the file at this time)"), CommandQuit},
        {new Command("!", "Show info about file"), CommandDocInfo},
        {new Command("/", "List all the lines within the file"), CommandDocPrint},
        {new Command("?", "Display this help menu"), CommandHelp},
    };
    
    public static void QueryCommandInput()
    {
        PrintDocLine(Doc.Buffer.Position.Y);
        Console.Write("> ");
        string? input = Console.ReadLine().ToLower();

        if (input == "") return;

        try
        {
            _commandMap.FirstOrDefault(x => x.Key.CommandName == input).Value();
        }
        catch (NullReferenceException)
        {
            Message("Invalid command. Try again", Events.Type.Error);
        }
    }
    
    /* COMMANDS IMPLEMENTATION
     * Note: Commands must be in the specified order in which they are created in the command map
     */
    
    public static void CommandBufferInsert()
    {
        string insertionData = Console.ReadLine();
        Doc.Buffer.Insert(insertionData);
    }
    
    public static void CommandBufferAppendLine()
    {
        Doc.Buffer.AppendLine();
    }

    public static void CommandBufferDelete()
    {
        Doc.Buffer.Delete();
    }

    public static void CommandBufferDeleteAmount()
    {
        int amount = QueryIntegerInput("Enter the specified amount of times to delete characters", true);
        Doc.Buffer.Delete(amount);
    }

    public static void CommandBufferDeleteLine()
    {
        Doc.Buffer.EraseLine();
        Doc.Buffer.Delete();
    }

    public static void CommandBufferDeleteToEndOfLine()
    {
        Doc.Buffer.DeleteToEndOfLine();
    }
    
    public static void CommandBufferDeleteToStartOfLine()
    {
        Doc.Buffer.DeleteToStartOfLine();;
    }

    public static void CommandBufferCopy()
    {
        SessionClipboard.Copy(Doc.Buffer.GetCurrentLine());
    }

    public static void CommandBufferCut()
    {
        SessionClipboard.Copy(Doc.Buffer.GetCurrentLine());
        Doc.Buffer.EraseLine();
    }

    public static void CommandBufferPaste()
    {
        Doc.Buffer.Insert(SessionClipboard.Paste());
    }

    public static void CommandMoveCursorLeft()
    {
        Doc.Buffer.Position.Left();
    }
    
    public static void CommandMoveCursorRight()
    {
        Doc.Buffer.Position.Right();
    }
    
    public static void CommandMoveCursorUp()
    {
        Doc.Buffer.Position.Up();
    }
    
    public static void CommandMoveCursorDown()
    {
        Doc.Buffer.Position.Down();
    }

    public static void CommandMoveCursorEnd()
    {
        Doc.Buffer.Position.End();
    }
    
    public static void CommandMoveCursorHome()
    {
        Doc.Buffer.Position.Home();
    }

    public static void CommandMoveCursorToLine()
    {
        
        int lineNumber = QueryIntegerInput("Enter line number to go to", true);
        Doc.Buffer.Position.GotoLine(lineNumber);
    }

    public static void CommandPrintEditorCursorPos()
    {
        int x = Doc.Buffer.Position.X;
        int y = Doc.Buffer.Position.Y;
        
        Console.WriteLine($"X: {x}, Y: {y}");
    }

    public static void CommandDocumentOpenFile()
    {
        string path = QueryInput("Enter the file name and/or path to load");
        
        Doc.LoadFile(path);
    }
    
    public static void CommandDocumentSaveFile()
    {
        bool saved = Doc.SaveFile();
        if (saved) return;

        string fileName = QueryInput("Enter a name for the new file: ");
        
        if (File.Exists(fileName))
        {
            bool overwrite = QueryYnInput("File with that name already exists. Overwrite anyway?");
            if (!overwrite) return;
        }
        
        Doc.SetFileProperties(fileName);
        Doc.SaveFile();
    }

    public static void CommandQuit()
    {
        if (Doc.Modified)
        {
            bool forceQuit = QueryYnInput("File has not yet been saved. Are you sure you want to quit?");
            if (!forceQuit)
            {
                CommandDocumentSaveFile();
                return;
            }
        }
        Running = false;
    }
    
    public static void CommandDocInfo()
    {
        Console.WriteLine($"\"{Doc.FileName}\"");
        Console.WriteLine($"Len: {Doc.Buffer.LineCount}");
        
        string status = Doc.Modified ? "Modified" : "Open";
        Console.WriteLine($"Status: {status}");
    }

    public static void CommandDocPrint()
    {
        Message("Printing all lines within the buffer...", Events.Type.Normal);
        for (int i = 0; i < Doc.Buffer.LineCount; ++i)
        {
            PrintDocLine(i, false);
        }
        Console.WriteLine();
    }
    
    public static void CommandHelp()
    {
        Console.WriteLine("\nCommands list:\n");
        
        foreach (var command in _commandMap)
        {
            Console.WriteLine($"{command.Key.CommandName}");
            Console.WriteLine($"    {command.Key.CommandDescription}");
        }
        Console.WriteLine();
    }
}