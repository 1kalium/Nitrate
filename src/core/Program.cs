namespace Nitrate;

public static class Settings
{
    public const string Version = "Nitrate Text Editor v0.31 - codename Aleph";
    public const int ShiftWidth = 4;
}

class Program
{
    static void Main(string[] args)
    {
        SimpleModeSession.StartSession(args);
        SimpleModeSession.MainLoop();
    }
}