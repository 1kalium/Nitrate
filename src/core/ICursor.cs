namespace Nitrate;

/// <summary>
/// Generic object descriptor for a cursor like object
/// </summary>
public interface ICursor
{
    public int X { get; set; }
    public int Y { get; set; }
    void Left(int amount = 1);
    void Right(int amount = 1);
    void Up(int amount = 1);
    void Down(int amount = 1);
    void JumpToNextWord(int amount = 1);
    void JumpToPreviousWord(int amount = 1);
    void Home();
    void End();
    void GotoStart();
    void GotoEnd();
    void _GotoPosition(int x, int y);
    bool IsAtStartOfBuffer();
    bool IsAtEndOfBuffer();
}