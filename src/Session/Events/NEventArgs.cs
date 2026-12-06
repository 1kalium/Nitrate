namespace Nitrate.Events;

public enum Type
{
    Normal,
    Error,
    Warning,
}

public class NEventArgs : EventArgs
{
    public string Message;
    public Type EventType;
}