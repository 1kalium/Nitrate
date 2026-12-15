using Nitrate.Events;

namespace Nitrate;

/// <summary>
/// The Document object represents a file, and it's associated data (the buffer) It's basically a meta interface
/// for the buffer object.
/// </summary>
public class Document
{
    public readonly Buffer Buffer = new();
    public FileInfo Info { get; private set; }
    public readonly DocumentString String;
    public bool FileLoaded;
    public bool Modified => Buffer.State == Buffer.BufferState.Modified;
    public EventHandler<DocumentEventArgs>? DocEventHandler;
    private readonly DocumentEventArgs _eventArgs = new();
    
    public Document()
    {
        Info = new FileInfo("Untitled");
        String = new DocumentString(this);
    }
    
    public Document(string path)
    {
        LoadFile(path);
    }

    private void InvokeEvent(Events.Type type, DocumentEvent docEvent, string message)
    {
        _eventArgs.DocEvent = docEvent;
        _eventArgs.Message = message;
        _eventArgs.EventType = type;
        DocEventHandler?.Invoke(this, _eventArgs);
    }
    
    public void LoadFile(string path)
    {
        if (!Path.Exists(path))
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileNotFound, "Failed to load file. Specified file or path does not exist.");
            return;
        }

        Info = new FileInfo(path);
        
        bool loaded = Buffer.LoadFile(Info.FullName);
        
        if (!loaded)
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileTypeError, "Incorrect file type provided. May be a directory.");
            return;
        }

        FileLoaded = true;

        InvokeEvent(Events.Type.Normal, DocumentEvent.FileLoaded, $"File '{Info.Name}' opened for editing.");
    }

    public static string GetFileNameFromArgs(string[] args)
    {
        if (args.Length > 0)
        {
            // Assume the last argument provided is the file provided to edit.
            string getFile = args.Last();
            if (Path.Exists(getFile))
                return getFile;
        }

        return "";
    }

    public void SaveFile(string? path = null)
    {
        if (path != null)
            Info = new FileInfo(path);
        
        bool saved = Buffer.SaveFile(Info.FullName);
        
        if (!saved)
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileNotFound, "Incorrect file type provided. May be a directory.");
            return;
        }

        FileLoaded = true;
        
        InvokeEvent(Events.Type.Normal, DocumentEvent.FileSaved, $"File '{Info.Name}' has been written to disk.");
    }

    public string GetBufferState()
    {
        switch (Buffer.State)
        {
            case Buffer.BufferState.Normal:
                return "";
            case Buffer.BufferState.Modified:
                return "(modified)";
            case Buffer.BufferState.Saved:
                return "(saved)";
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}