using System.Text;

namespace Nitrate.Main;

public class DisplayBuffer
{
    private StringBuilder _buffer = new();
    private bool _debug = true;

    public void Append(string s)
    {
        if (_debug)
            Console.Write(s);
        else
            _buffer.Append(s);
    }
    
    public void Append(char c)
    {
        if (_debug)
            Console.Write(c);
        else
            _buffer.Append(c);
    }

    public void AppendEmpty()
    {
        if (_debug)
            Console.WriteLine();
        else
            _buffer.Append('\n');
    }

    public void Flush()
    {
        if (_debug) return;
        Console.WriteLine(_buffer.ToString());
        _buffer.Clear();
    }
}

public class DrawEventArgs : EventArgs
{
    public WindowBase window;
}