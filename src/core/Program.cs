using Nitrate.Main;
using Type = Nitrate.Events.Type;

namespace Nitrate;

public static class Settings
{
    public const string Version = "Nitrate Text Editor 0.4 (codename: Bet)";
    public const string Banner = "You are currently running a very early beta build of the program. " +
                                 "Many essential functions you may expect within a regular text editor may be incomplete, buggy or entirely absent. Use at your own discretion. " +
                                 "We are not held liable for possible unintended data manipulation or data loss side-effects";
    public const int ShiftWidth = 4;
    public static bool ReadBanner = false;
    public static bool SkipBanner = true;  // <-- NOTE: Disable this during release!!!
}


class Program
{
    static void Main(string[] args)
    {
        if (Settings.SkipBanner)
        {
            MainSession.StartSession(args);
            return;
        }
        
        if (args.Length > 1 && args.First() == "tui")
        {
            if (DisplayTUIModeWarning())
                MainSession.StartSession(args);
            else
            {
                Settings.ReadBanner = true;
                SimpleModeUtils.Message("Continuing in Simple Mode...", Type.Normal);
            }
        }
        SimpleModeSession.StartSession(args);
    }

    private static bool DisplayTUIModeWarning()
    {
        SimpleModeUtils.Message(Settings.Banner, Type.Warning);
        return SimpleModeUtils.QueryYnInput("Use risky program? (Selecting 'n' will continue in stable CLI mode)");
    }
}