using Nitrate.Session.Main;

namespace Nitrate.Main.Components;

public class EditorTopBar : DualBar
{
    private Editor Editor => MainSession.EditorPane;

    public EditorTopBar()
    {
        // Idk why I have to seal the deals for these functions but okay
        // My IDE is a fucking idiot sometimes istg
        LeftLabel = new Label();
        RightLabel = new Label();

        UpdateLeftLabel(" " + Settings.Version);
        UpdateRightLabel(GetDocumentLocationText());

        Editor.TextChanged += OnEditorTextChanged;
        
        AddSubWindow(LeftLabel, RightLabel);
    }

    /// <summary>
    /// Left label doesn't need updating for the top bar since it just displays the program version.
    /// However, in future versions this may be changed but idk when.
    /// </summary>
    protected sealed override void UpdateLeftLabel(string contents)
    {
        if (LeftLabel.Text == contents) return;

        LeftLabel.Text = contents;
    }

    protected sealed override void UpdateRightLabel(string contents)
    {
        if (RightLabel.Text == contents) return;

        RightLabel.X = Width - contents.Length;
        RightLabel.Text = contents;
    }

    private string GetDocumentLocationText()
    {
        int percentage = Editor.Doc.Buffer.Position.Y + 1 / Editor.Doc.Buffer.LineCount * 100;
        int x = Editor.Doc.Buffer.Position.X + 1;
        int y = Editor.Doc.Buffer.Position.Y + 1;
        return $"Ln {x} / Col {y} / {percentage}% ";
    }

    private void OnEditorTextChanged(object? sender, EventArgs e)
    {
        UpdateRightLabel(GetDocumentLocationText());
    }
}