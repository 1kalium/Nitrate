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
        // SimpleModeSession.StartSession(args);
        MainSession.StartSession(args);
    }
}