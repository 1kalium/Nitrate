using Terminal.Gui.Drawing;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Nitrate.Main.Windows;

public class MainWindow : Window
{
    public MainWindow()
    {
        BorderStyle = LineStyle.None;
        
        EditorPane editor = new()
        {
            Width = Dim.Fill(),
            Height = Dim.Fill() - 1,
        };
        
        Shortcut s = new(Key.Empty, "Hello World", null);
        StatusBar statusBar = new();
        
        statusBar.Add(s);
        
        Add(editor, statusBar);
    }
}