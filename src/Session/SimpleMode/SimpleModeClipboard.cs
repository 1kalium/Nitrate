using Nitrate.Events;
using static Nitrate.Events.ClipboardEvent;

namespace Nitrate;

public class SimpleModeClipboard
{
    private string _copiedContents = "";
    public event EventHandler<ClipboardEventArgs> CBoardEventHandler;
    private readonly ClipboardEventArgs _eventArgs = new();

    public SimpleModeClipboard()
    {
    }

    public void Copy(string contents)
    {
        if (contents == "")
        {
            _eventArgs.Message = "Cannot copy empty contents.";
            _eventArgs.CBoardEvent = ProvidedContentsIsEmpty;
            CBoardEventHandler.Invoke(this, _eventArgs);
            return;
        }

        _copiedContents = contents;
    }

    public string Paste()
    {
        if (_copiedContents == "")
        {
            _eventArgs.Message = "Copy buffer is currently empty.";
            _eventArgs.CBoardEvent = BufferIsEmpty;
            CBoardEventHandler.Invoke(this, _eventArgs);
        }
        
        return _copiedContents;  // Nothing would be returned anyway if it was empty.
    }
}