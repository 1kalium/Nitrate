using Nitrate.Events;

namespace Nitrate;

/// <summary>
/// The Document object represents a file, and it's associated data (the buffer) It's basically a meta interface
/// for the buffer object.
/// </summary>
public class Document
{
    public readonly Buffer Buffer = new();
    public string FileName = "Untitled";
    private string _filePath = Directory.GetCurrentDirectory();
    private bool _fileLoaded;
    public bool Modified => Buffer.State == Buffer.BufferState.Modified;
    public EventHandler<DocumentEventArgs>? DocEventHandler;
    private readonly DocumentEventArgs _eventArgs = new();
    
    public Document()
    {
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

    public bool LoadFile(string path)
    {
        if (!Path.Exists(path))
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileNotFound, "Failed to load file. Specified file or path does not exist.");
            return false;
        }

        SetFileProperties(path);
        
        bool loaded = Buffer.LoadFile(_filePath);
        if (!loaded)
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileTypeError, "Incorrect file type provided. May be a directory.");
            return false;
        }

        InvokeEvent(Events.Type.Normal, DocumentEvent.FileLoaded, $"File '{FileName}' opened for editing.");
        
        return false;
    }

    public void SetFileProperties(string path)
    {
        _filePath = Path.GetFullPath(path);
        FileName = Path.GetFileName(_filePath);
        _fileLoaded = true;
    }

    public bool SaveFile()
    {
        if (!_fileLoaded)
        {
            return false;
        }
        
        bool saved = Buffer.SaveFile(_filePath);
        if (!saved)
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileNotFound, "Incorrect file type provided. May be a directory.");
            return false;
        }

        InvokeEvent(Events.Type.Normal, DocumentEvent.FileSaved, $"File '{FileName}' has been written to disk.");
        return true;
    }
}