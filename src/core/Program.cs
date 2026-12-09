namespace Nitrate;

public static class State
{
    public const string Version = "Nitrate Text Editor v0.2 - codename Aleph";
    public const int TabStop = 4;
}

class Program
{
    static void Main(string[] args)
    {
        SimpleModeSession.StartSession(args);
        SimpleModeSession.MainLoop();
    }
}