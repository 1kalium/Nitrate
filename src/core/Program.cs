namespace Nitrate;

public static class Settings
{
    public const string Version = "Nitrate Text Editor 0.4 (codename: Bet)";
    public const string Banner = "You are currently running a very early beta build of the program. " +
                                 "Many essential functions you may expect within a regular text editor may be incomplete, buggy or entirely absent. Use at your own discretion. " +
                                 "We are not held liable for possible unintended data manipulation or data loss side-effects";
    public const int ShiftWidth = 4;
}

class Program
{
    static void Main(string[] args)
    {
        SimpleModeSession.StartSession(args);
    }
}