using Microsoft.VisualBasic.CompilerServices;

namespace Nitrate;

using static SimpleModeSession;
using static SimpleModeCommands;

public static class SimpleModeUtils
{
    private static void ConsoleWriteCharInverted(char c)
    {
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.Black;
        Console.Write(c);
        Console.ResetColor();
    }
    
    // TODO: Get visual X rendered somehow
    public static void PrintDocLine(int y, bool highlight = true)
    {
        string line = Doc.Buffer.GetLine(y);

        int posX = Doc.Buffer.Position.X;
        
        Console.Write($" {y + 1,-4} |");

        int visualX = 0;

        for (int i = 0; i < line.Length; ++i) 
        {
            // Jump to the next tabstop
            if (line[i] == '\t')
            {
                int width = Settings.ShiftWidth - i % Settings.ShiftWidth;
                visualX += width;
                
                for (int j = 0; j < width; ++j)
                {
                    if (i + j == visualX)
                        ConsoleWriteCharInverted(' ');
                    else
                        Console.Write(' ');
                }

                ++visualX;
            }
            
            // Show a faux cursor
            if (i == posX && highlight)
                ConsoleWriteCharInverted(line[i]);
            else
                Console.Write(line[i]);
        }
        
        // Show the faux cursor beyond the line
        if (posX >= line.Length && highlight)
        {
            ConsoleWriteCharInverted(' ');
        }
        
        Console.WriteLine();
    }

    public static string QueryInput(string prompt = "", string caret = "")
    {
        string input;
        do
        {
            Console.WriteLine($"\n{prompt}");
            Console.Write(caret);
            input = Console.ReadLine();
        } while (input == "");
        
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