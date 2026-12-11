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
        // Argument parsing
        // TODO: Deal with arguments later, let's just get the main interface up and running
        // Command simpleMode = new("simple")
        // {
        //     Description = "Launches the program in command-line prompt only mode."
        // };
        //
        //
        // RootCommand rootCommand = new("Simple console text editor written in C#");
        // rootCommand.Subcommands.Add(simpleMode);
        //
        // simpleMode.SetAction(_ =>
        // {
        //     SimpleModeSession.StartSession(args);
        //     Environment.Exit(0);
        // });
        //
        // rootCommand.Parse(args).Invoke();
        //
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