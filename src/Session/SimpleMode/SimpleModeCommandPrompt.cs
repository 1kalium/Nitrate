namespace Nitrate;

using static SimpleModeCommands;
using static SimpleModeSession;
using static SimpleModeUtils;

public class SimpleModeCommandPrompt
{

    public SimpleModeCommandPrompt()
    {
    }
    
    public void Query()
    {
        PrintDocLine(Doc.Buffer.Position.Y);
        Console.Write("> ");
        string input = Console.ReadLine().ToLower();
        
        ParseInput(input);
    }

    private void ParseInput(string input)
    {
        string[] args = input.Split(' ');

        foreach (string arg in args)
        {
            Console.WriteLine(arg);
        }
        // if (input == "") return;
        //
        // try
        // {
        //     CommandMap.FirstOrDefault(x => x.Key.CommandName == input).Value();
        // }
        // catch (NullReferenceException)
        // {
        //     Message("Invalid command. Try again", Events.Type.Error);
        // }
    }
}