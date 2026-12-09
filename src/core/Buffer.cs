namespace Nitrate;

/// <summary>
/// The buffer stores the file contents into memory, and allows insertion/deletion operations upon
/// the loaded data. The position of insertion/deletion is determined by the position of the BufferPosition object.
/// </summary>
public class Buffer
{
    public enum BufferState
    {
        Normal,
        Modified,
        Saved,
    }
    
    private List<string> _buffer;
    public BufferCursor Cursor;
    private const int MaxDeleteAmount = byte.MaxValue;  // TODO: Do something with this I guess

    // Getters and setters
    public BufferState State { get; private set; }
    public int LineCount => _buffer.Count;

    // Constructor
    public Buffer()
    {
        _buffer = [""];
        Cursor = new BufferCursor(this, 0, 0);
        State = BufferState.Normal;
    }

    /* File operations */
    
    /// <summary>
    /// Loads the specified file into memory (buffer) for viewing and editing.
    /// </summary>
    /// <exception cref="FileNotFoundException">Thrown if the file does not exist.</exception>
    public bool LoadFile(string path)
    {
        if (!Path.Exists(path))
        {
            throw new FileNotFoundException("Failed to load file into buffer. Specified file does not exist.");
        }

        try
        {
            _buffer = File.ReadLines(path).ToList();
        }
        catch (Exception e)
        {
            return false;
        }

        if (_buffer.Count < 1)
            _buffer = [""];

        return true;
    }

    /// <summary>
    /// Writes the buffer back onto disk. This action overwrites all old content.
    /// </summary>
    public bool SaveFile(string path)
    {
        FileStream file;
        try
        {
            file = File.OpenWrite(path);
        }
        catch (Exception e)
        {
            return false;
        }
        
        using (var writer = new StreamWriter(file))
        {
            for (int i = 0; i < _buffer.Count - 1; ++i)
            {
                writer.WriteLine(_buffer[i]);
            }
            // Write the last line without a newline
            writer.Write(_buffer[LineCount - 1]);
        }
        
        State = BufferState.Saved;
        return true;
    }
    
    /* Functionality */
    
    public void Reset()
    {
        _buffer = [""];
        Cursor = null;
        Cursor = new BufferCursor(this, 0, 0);
    }

    public bool IsEmpty()
    {
        return _buffer is [""];
    }

    public bool IsCurrentLineEmpty()
    {
        return _buffer[Cursor.Y] is "";
    }

    // NOTE: This should not be used outside of testing purposes
    public List<string> GetBuffer => _buffer;
    
    /// <summary>
    /// Returns a line from the specified index within the buffer.
    /// </summary>
    /// <param name="index">Index of the line to return</param>
    /// <returns>String</returns>
    /// <exception cref="IndexOutOfRangeException">If the index goes out of range</exception>
    public string GetLine(int index)
    {
        if (index < 0 || index > LineCount)
        {
            throw new NitrateBufferOperationException("Failed to get line. Specified index is out of range.");
        }

        return _buffer[index];
    }

    public string GetCurrentLine()
    {
        return _buffer[Cursor.Y];
    }

    /// <summary>
    /// Simple wrapper around Position.Y that increments it by 1 for visual purposes
    /// </summary>
    /// <returns>The current line number in the buffer</returns>
    public int GetLineNumber(int y)
    {
        return Cursor.Y + 1;
    }

    /// <summary>
    /// Inserts data into the current line at the current buffer position
    /// </summary>
    /// <param name="contents">The data which will be inserted</param>
    public void Insert(string contents)
    {
        _buffer[Cursor.Y] = _buffer[Cursor.Y].Insert(Cursor.X, contents);
        Cursor.Right(contents.Length);
        
        State = BufferState.Modified;
    }

    /// <summary>
    /// Deletes the specified amount of characters at the line. If the deletion operation is run if there's no contents
    /// within the line, it will wrap to the previous line or do nothing if at the beginning of the file.
    /// </summary>
    /// <param name="amount">Number of times to delete specified characters</param>
    
    // TODO: Make a more better implementation that takes into account all cases of deletion.
    public void Delete(int amount = 1)
    {
        // If true, the buffer state is set to modified assuming at least one operation has been conducted.
        bool operated = false;
        
        // Continue deleting characters by the amount in a non-empty buffer.
        while (amount > 0 && !IsEmpty())
        {
            // This prevents extraneous deletion from happening after a line deletion/join
            bool alreadyDeleted = false;
            
            // Take any contents to the right of the cursor and append it to the previous line
            if (Cursor.X <= 0 && Cursor.Y > 0)
            {
                JoinLine();
                alreadyDeleted = true;
            }
            
            // Delete the line if there is nothing left
            if (IsCurrentLineEmpty() && Cursor.Y > 0 && !alreadyDeleted)
            {
                DeleteLine();
                alreadyDeleted = true;
            }

            if (Cursor.X > 0 && !alreadyDeleted)
                DeleteCharacter();
            
            --amount;
            if (!operated)
                operated = true;
        }

        if (operated)
            State = BufferState.Modified;
    }

    public void EraseLine()
    {
        _buffer[Cursor.Y] = "";
        Cursor.Home();
    }

    private void DeleteLine()
    {
        --Cursor.Y;
        _buffer.RemoveAt(Cursor.Y + 1);
        Cursor.X = _buffer[Cursor.Y].Length;
    }

    private void JoinLine()
    {
        string salvagedLine = _buffer[Cursor.Y];
        DeleteLine();
        Insert(salvagedLine);
        Cursor.Left(salvagedLine.Length);
    }
    
    private void DeleteCharacter()
    {
        _buffer[Cursor.Y] = _buffer[Cursor.Y].Remove(Cursor.X - 1, 1);
        --Cursor.X;
    }
    
    // Misc deletion functions

    /// <summary>
    /// Get the current cursor X position, go to the end of the line and delete everything up until the cursor.
    /// </summary>
    public void DeleteToEndOfLine()
    {
        int oldX = Cursor.X;
        Cursor.End();
        int amountToDelete = Cursor.X - oldX;
        Delete(amountToDelete);
    }
    
    public void DeleteToStartOfLine()
    {
        while (Cursor.X > 0)
            Delete();
    }

    /// <summary>
    /// Cheekily taken from the old codebase as a quick fix for the lack of append currently ;-;
    /// Append inserts a new line, taking the content in front of the cursor and putting that on the new line.
    /// Likewise, the content behind the cursor is left on the current line.
    /// </summary>
    public void AppendLine(int amount = 1)
    {
        bool edited = false;
        while (amount > 0)
        {
            _buffer.Insert(Cursor.Y + 1, _buffer[Cursor.Y][Cursor.X..]);
            _buffer[Cursor.Y] = _buffer[Cursor.Y][..Cursor.X];
            Cursor.Down();
            Cursor.Home();

            if (!edited)
                edited = true;
            --amount;
        }

        if (edited)
            State = BufferState.Modified;
    }
    
    /* DEBUG */
    
    /// <summary>
    /// Prints the buffer cursor position, line count, and contents including the zero-based index of the line
    /// within the buffer.
    /// This should not be used anywhere else but testing purposes.
    /// </summary>
    public void DebugDump(bool awaitConfirmation = true)
    {
        Console.WriteLine($"Position: X: {Cursor.X}, Y: {Cursor.Y}");
        Console.WriteLine($"Line count: {_buffer.Count}");
        
        for (int i = 0; i < _buffer.Count; ++i)
        {
            Console.WriteLine($"[{i}] = \"{_buffer[i]}\"");
        }
        
        if (awaitConfirmation)
            Console.ReadLine();
    }
}