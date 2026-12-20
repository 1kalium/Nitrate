using Nitrate.Main;

namespace Nitrate;

public static class Settings
{
    public const string Version = "Nitrate Text Editor 0.4 (codename: Bet)";
    public const int ShiftWidth = 4;
}

class Program
{
    static void Main(string[] args)
    {
        /* Temporary, haphazard CLI arguments checking. Allows for switching between both modes.
         TODO: Use System.CommandLine for the full v0.4 for a much more robust system. */
        if (args.Length > 1)
        {
            if (args.First().ToLower() == "tui")
                MainSession.StartSession(args);
            return;
        }
        SimpleModeSession.StartSession(args);
    }
}