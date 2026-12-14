namespace Nitrate;

public class DocumentString
{
    private Document _doc;

    public DocumentString(Document document)
    {
        _doc = document;
    }

    public string GetBufferState()
    {
        return _doc.Buffer.State switch
        {
            Buffer.BufferState.Normal => "",
            Buffer.BufferState.Modified => "(modified)",
            Buffer.BufferState.Saved => "(saved)",
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    public string GetBufferPosition(bool truePos = false)
    {
        int percentage = _doc.Buffer.Cursor.Y / _doc.Buffer.LineCount * 100;
        return $"Ln {_doc.Buffer.Cursor.Y + 1} / Col {_doc.Buffer.Cursor.X} / {percentage}%";
    }
}