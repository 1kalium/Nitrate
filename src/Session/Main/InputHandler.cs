namespace Nitrate.Main;

public class InputHandler
{
    public static event EventHandler<ConsoleKeyInfo>? KeyPressed;

    /* TODO: Assigning windows to a global event handler may not be the best idea, we should try
     having it raise events on currently active windows, but we don't really have an efficient way
     of doing such things like that yet. */
    public static void QueryInput()
    {
        if (!Console.KeyAvailable) return;
        ConsoleKeyInfo key = Console.ReadKey(true);
        KeyPressed?.Invoke(typeof(InputHandler), key);
    }
}