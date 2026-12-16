using System.Text;

namespace Nitrate.Main;

public class DisplayBuffer
{
    private StringBuilder _buffer = new();

    public void Append(string contents)
    {
        _buffer.Append(contents);
    }

    public void AppendEmpty()
    {
        _buffer.Append('\n');
    }

    public void Flush()
    {
        Console.WriteLine(_buffer.ToString());
        _buffer.Clear();
    }
}