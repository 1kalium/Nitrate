using Type = Nitrate.Events.Type;

namespace Nitrate;

using static SimpleModeCommands;
using static SimpleModeSession;
using static SimpleModeUtils;

public class SimpleModeCommandPrompt
{
    public void Query()
    {
        PrintDocLine(Doc.Buffer.Position.Y);
        Console.Write("> ");
        
        string input = Console.ReadLine().ToLower();
        if (input == "") return;
        
        string[] args = input.Split(' ');
        string command = args.First();
            
        try
        {
            CommandMap.FirstOrDefault(x => x.Key.CommandName == command).Value(args[1..]);
        }
        catch (NullReferenceException)
        {
            Message("Invalid command. Try again", Events.Type.Error);
        }
    }

    public int ParseInt(string soCalledInt)
    {
        if (!int.TryParse(soCalledInt, out int actualInt))
        {
            Message("Not an integer.", Type.Error);
            return 1;  // 1 is returned to do a regular operation on something that can take multiple amounts of actions.
        }

        return actualInt;
    }
}