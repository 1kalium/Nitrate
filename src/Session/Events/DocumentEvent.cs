namespace Nitrate.Events;

public enum DocumentEvent
{
    FileNotFound,
    FileLoaded,
    FileTypeError,
    FileSaved,
}

public class DocumentEventArgs : NEventArgs
{
    public DocumentEvent DocEvent;
}