using System;

namespace Nitrate;

public partial class Buffer
{
    public event EventHandler? FileLoaded;
    public event EventHandler? FileSaved;
    public event EventHandler? BufferModified;
}