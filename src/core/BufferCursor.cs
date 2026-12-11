using System.Reflection.Metadata;
using System.Text.RegularExpressions;

namespace Nitrate;

/// <summary>
/// This class defines the cursor (editing) position within a text buffer.
/// </summary>
public partial class BufferCursor : ICursor
{
    private Buffer _buffer;
    public int X { get; set; }
    public int Y { get; set; }

    public BufferCursor(Buffer buffer, int x, int y)
    {
        _buffer = buffer;
        X = x;
        Y = y;
    }
    
    /// <summary>
    /// Snap the cursor to the end of a line if the cursor is greater than the length of the line.
    /// </summary>
    private void ClampX()
    {
        X = Math.Min(X, _buffer.GetLine(Y).Length);
    }

    /// <summary>
    /// Used for getting the horizontal position of the cursor in consideration of tabstops.
    /// Taken from the old codebase as well, which was taken from the Kilo text editor's way of
    /// doing tabs.
    /// </summary>
    /// <returns>The calculated X</returns>
    public int GetVisualX()
    {
        int offsetX = 0;
        string line = _buffer.GetLine(Y);
        
        for (int i = 0; i < X; ++i)
        {
            if (line[i] == '\t')
                offsetX += Settings.ShiftWidth - offsetX % Settings.ShiftWidth;
        }

        return offsetX;
    }

    // TODO: Wrap to end of previous line if applicable
    public void Left(int amount = 1)
    {
        while (amount > 0 && !IsAtStartOfBuffer())
        {
            int changedX = X - 1;
            bool reachedStartOfLine = false;

            if (changedX < 0)
            {
                reachedStartOfLine = true;
                
                Up();
                End();
            }

            if (!reachedStartOfLine)
                X -= 1;

            --amount;
        }
    }

    public void Right(int amount = 1)
    {
        // Continue going right as long as we're not at the end of the buffer
        while (amount > 0 && !IsAtEndOfBuffer())
        {
            int changedX = X + 1;
            bool reachedEndOfLine = false;
            
            // Move to the next line if the cursor is at the end of the line
            if (changedX > _buffer.GetLine(Y).Length)
            {
                reachedEndOfLine = true;
                
                Down();
                Home();
            }

            if (!reachedEndOfLine)
                X += 1;
            
            --amount;
        }
    }

    public void Up(int amount = 1)
    {
        int changedY = Y - amount;

        if (changedY < 0)
        {
            amount = 0;
            Home();  // Jump to start of line
        }
        
        Y -= amount;
        
        ClampX();
    }

    public void Down(int amount = 1)
    {
        int changedY = Y + amount;

        if (changedY > _buffer.LineCount - 1)
        {
            Y = _buffer.LineCount - 1;
            End();  // Jump to end of the last line
        }
        else
            Y += amount;

        ClampX();
    }
    
    public void JumpToNextWord(int amount = 1)
    {
        while (amount > 0 && !IsAtEndOfBuffer())
        {
            string line = _buffer.GetLine(Y);
            
            // If we're already at the end of a line (or empty line), then jump to the next one
            if (X >= line.Length && Y + 1 < _buffer.LineCount || line == "")
            {
                Right();
                --amount;
                continue;
            }
            
            MatchCollection wordTokens = GetWhitespaceTokenFromCurrentPosition(line);

            foreach (Match token in wordTokens)
            {
                // Check if the match's index is near the cursor, then jump to that index
                if (token.Index >= X)
                {
                    X = Math.Min(line.Length, X + token.Length);
                    break;
                }
            }

            --amount;
        }
    }

    // TODO: Make this work
    public void JumpToPreviousWord(int amount = 1)
    {
        while (amount > 0 && !IsAtStartOfBuffer())
        {
            string line = _buffer.GetLine(Y);

            if (X == 0 && Y - 1 >= 0 || line == "")
            {
                Left();
                --amount;
                continue;
            }
        
            MatchCollection wordTokens = GetWhitespaceTokenFromCurrentPosition(line, all:true);
            
            foreach (Match token in wordTokens.Reverse())
            {
                if (token.Index <= X)
                {
                    X = Math.Max(0, X - (X - token.Index + 1));
                    break;
                }
            }
            
            // Take into consideration for extraneous whitespace at the beginning of a line.
            while (X <= wordTokens.First().Index && X > 0)
            {
                Left();
            }
            
            --amount;
        }
    }

    private MatchCollection GetWhitespaceTokenFromCurrentPosition(string line, bool all = false)
    {
        Regex regex = WhitespaceRegex;
        return !all ? regex.Matches(line, X) : regex.Matches(line);
    }
    
    // Other implementations
    public void Home()
    {
        X = 0;
    }

    public void End()
    {
        X = _buffer.GetLine(Y).Length;
    }

    /// <summary>
    /// Jump to a specific line within the buffer
    /// </summary>
    /// <param name="lineNumber">A one-based index representing a line within the buffer</param>
    public void GotoLine(int lineNumber)
    {
        if (lineNumber < 1)
            lineNumber = 1;
        else if (lineNumber > _buffer.LineCount)
            lineNumber = _buffer.LineCount;
            
        Y = lineNumber - 1;
        ClampX();
    }

    public void GotoStart()
    {
        Y = 0;
    }

    public void GotoEnd()
    {
        Y = _buffer.LineCount;
    }

    public void _GotoPosition(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool IsAtStartOfBuffer()
    {
        return X <= 0 && Y <= 0;
    }
    
    public bool IsAtEndOfBuffer()
    {
        return X >= _buffer.GetLine(Y).Length && Y >= _buffer.LineCount - 1;
    }

    [GeneratedRegex(@"\S+")]
    private static partial Regex WhitespaceRegex { get; }
}
