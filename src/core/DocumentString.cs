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
        int percentage = _doc.Buffer.Position.Y / _doc.Buffer.LineCount * 100;
        int offset = Convert.ToInt32(truePos);  // true would mean line 0 would be displayed as line 1, and vice versa.
        return $"Ln {_doc.Buffer.Position.Y + offset} / Col {_doc.Buffer.Position.X + offset} / {percentage}%";
    }
}