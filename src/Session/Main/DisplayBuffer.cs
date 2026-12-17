using System.Text;

namespace Nitrate.Main;

public class DisplayBuffer
{
    private StringBuilder _buffer = new();
    private bool _useConsoleWrite = false;

    public void Append(string s)
    {
        if (_useConsoleWrite)
            Console.Write(s);
        else
            _buffer.Append(s);
    }
    
    public void Append(char c)
    {
        if (_useConsoleWrite)
            Console.Write(c);
        else
            _buffer.Append(c);
    }

    public void AppendEmpty()
    {
        if (_useConsoleWrite)
            Console.WriteLine();
        else
            _buffer.Append('\n');
    }

    public void Flush()
    {
        if (_useConsoleWrite) return;
        Console.Write(_buffer.ToString());
        _buffer.Clear();
    }
}

public class DrawEventArgs : EventArgs
{
    public WindowBase window;
}