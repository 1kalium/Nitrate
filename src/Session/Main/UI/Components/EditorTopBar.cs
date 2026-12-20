using Nitrate.Session.Main;

namespace Nitrate.Main.Components;

public class EditorTopBar : Bar
{
    private Editor Editor => MainSession.EditorPane;
    private Document Doc => MainSession.Doc;
    private Label _leftLabelSettingsVer = new() { Text = Settings.Version };
    private Label _rightLabelDocLoc = new();

    public EditorTopBar()
    {
        TextDirection = TextDirectionEnum.RightToLeft;
        // Assign event handlers
        Editor.TextChanged += OnEditorTextChanged;
        
        // Add sub-labels
        _rightLabelDocLoc.Text = UpdateRightLabel();
        
        AddSubWindow(_leftLabelSettingsVer, _rightLabelDocLoc);
    }

    private void OnEditorTextChanged(object? sender, EventArgs e)
    {
        UpdateRightLabel();
    }

    private string UpdateRightLabel()
    {
        SetNeedsDraw();
        int percentage = Doc.Buffer.Position.Y + 1 / Doc.Buffer.LineCount;
        return $"Ln {Doc.Buffer.Position.Y + 1} / Col {Doc.Buffer.Position.X + 1} / {percentage}%";
    }
}