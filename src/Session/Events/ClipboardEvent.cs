namespace Nitrate.Events;

public enum ClipboardEvent
{
    Copied,
    Pasted,
    BufferIsEmpty,
    ProvidedContentsIsEmpty,
}

public class ClipboardEventArgs : NEventArgs
{
    public ClipboardEvent CBoardEvent;
}