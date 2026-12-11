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
    public bool FileLoaded;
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
    
    public void SetFileProperties(string path)
    {
        _filePath = Path.GetFullPath(path);
        FileName = Path.GetFileName(_filePath);
    }

    public void LoadFile(string path)
    {
        if (!Path.Exists(path))
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileNotFound, "Failed to load file. Specified file or path does not exist.");
            return;
        }

        SetFileProperties(path);
        
        bool loaded = Buffer.LoadFile(_filePath);
        if (!loaded)
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileTypeError, "Incorrect file type provided. May be a directory.");
            return;
        }

        FileLoaded = true;

        InvokeEvent(Events.Type.Normal, DocumentEvent.FileLoaded, $"File '{FileName}' opened for editing.");
    }


    public void SaveFile()
    {
        if (!FileLoaded)
        {
            return;
        }
        
        bool saved = Buffer.SaveFile(_filePath);
        if (!saved)
        {
            InvokeEvent(Events.Type.Error, DocumentEvent.FileNotFound, "Incorrect file type provided. May be a directory.");
            return;
        }
        
        InvokeEvent(Events.Type.Normal, DocumentEvent.FileSaved, $"File '{FileName}' has been written to disk.");
    }
}