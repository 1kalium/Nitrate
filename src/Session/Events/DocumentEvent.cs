namespace Nitrate.Events;

public enum DocumentEvent
{
    FileNotFound,
    FileLoaded,
    FileNotYetLoaded,
    FileSaved,
}

public class DocumentEventArgs : NEventArgs
{
    public DocumentEvent DocEvent;
}