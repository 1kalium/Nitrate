using Microsoft.VisualBasic.CompilerServices;

namespace Nitrate;

using static SimpleModeSession;
using static SimpleModeCommands;

public static class SimpleModeUtils
{
    public static void PrintDocLine(int y, bool showCursor = true)
    {
        string line = Doc.Buffer.GetLine(y);
        
        Console.Write($" {y + 1}|");
        
        for (int i = 0; i < line.Length; ++i) 
        {
            // Show a faux cursor
            if (i == Doc.Buffer.Position.X && showCursor)
            {
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
            }
            Console.Write(line[i]);
            
            Console.ResetColor();
        }
        Console.WriteLine();
    }

    public static string QueryInput(string prompt = "", string caret = "")
    {
        Console.WriteLine($"\n{prompt}");
        Console.Write(caret);
        string input = Console.ReadLine();
        return input;
    }

    public static bool QueryYnInput(string prompt)
    {
        bool yes;
        
        while (true)
        {
            Console.WriteLine($"\n{prompt} (y/n)");
            string input = Console.ReadLine().ToLower();

            if (input == "")
                continue;

            if (input == "y" || input == "yes")
            {
                yes = true;
                break;
            }

            yes = false;
            break;
        }

        return yes;
    }
    
    public static int QueryIntegerInput(string prompt, bool tryOnce)
    {
        bool inputSucceeded = false;
        int integer = 0;

        while (!inputSucceeded)
        {
            string input = QueryInput(prompt, "(int) ");

            if (int.TryParse(input, out integer))
            {
                inputSucceeded = true;
                continue;
            }

            if (tryOnce)
            {
                Message("Invalid integer. Aborting operation.", Events.Type.Error);
                return 0;
            }
            Message("Invalid integer.", Events.Type.Error);
        }

        return integer;
    }
    
    /* Messages */
    
    public enum MessageType
    {
        None,
        Warning,
        Error
    }

    /// <summary>
    /// Used for displaying notice/error messages to the user
    /// </summary>
    /// <param name="message">Thing to display, duh</param>
    /// <param name="type">Type of event to present</param>
    public static void Message(string message, Events.Type type)
    {
        Console.WriteLine($"\n*** {GetMessageType(type)}{message} ***\n");
    }

    private static string GetMessageType(Events.Type type)
    {
        switch (type)
        {
            case Events.Type.Normal:
                break;
            case Events.Type.Error:
                return "ERROR: ";
            case Events.Type.Warning:
                return "WARN: ";
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, null);
        }

        return "";
    }
}