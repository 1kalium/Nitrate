using Terminal.Gui.Drawing;
using Terminal.Gui.Editor.Document;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Nitrate.Main.Windows;

public class MainWindow : Window
{
    public MainWindow()
    {
        BorderStyle = LineStyle.None;

        
        Shortcut s = new(Key.Empty, "Hello World", null);
        StatusBar statusBar = new();
        
        statusBar.Add(s);
        
        EditorPane editor = new()
        {
            X = 0,
            Y = Pos.Bottom(statusBar),
            Width = Dim.Fill(),
            Height = Dim.Fill(statusBar),
            ConvertTabsToSpaces = true,
        };

        editor.Document = new TextDocument();
        
        Add(editor, statusBar);
    }
}