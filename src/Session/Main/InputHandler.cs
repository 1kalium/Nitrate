namespace Nitrate.Main;

public static class InputHandler
{
    public class InputEventArgs : EventArgs
    {
        public ConsoleKeyInfo KeyInfo;
    }
    
    public static event EventHandler<InputEventArgs> KeyPressed;

    public static void QueryInput()
    {
        if (Console.KeyAvailable)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
            OnKeyPressed(key);
        }
    }

    public static void OnKeyPressed(ConsoleKeyInfo key)
    {
        InputEventArgs e = new() { KeyInfo = key };
        KeyPressed.Invoke(typeof(InputHandler), e);
    }
}