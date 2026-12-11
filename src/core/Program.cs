// using System.CommandLine;
// using System.CommandLine.Invocation;
// using System.CommandLine.Parsing;

namespace Nitrate;

public static class Settings
{
    public const string Version = "Nitrate Text Editor v0.4 - codename Bet";
    public const int ShiftWidth = 4;
}

class Program
{
    static void Main(string[] args)
    {
        // TODO: Create a new branch for command line arguments, can't deal with ts rn
        if (args.Length > 1)
        {
            if (args.First() == "tui")
            {
                MainSession.StartSession(args);
            }
        }
        
        SimpleModeSession.StartSession(args);
    }
}