namespace SportProkat.Views;

public class EntryDialog : Form
{
    private readonly FlowLayoutPanel fields = new() { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(15) };
    private readonly ToolTip tips = new();
    public EntryDialog(string title)
    {
        Text = title;
        Size = new Size(690, 530);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10) };
        var save = new Button { Text = "Подтвердить", DialogResult = DialogResult.OK, AutoSize = true, MinimumSize = new Size(140, 34) };
        var cancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, AutoSize = true, MinimumSize = new Size(110, 34) };
        buttons.Controls.Add(save);
        buttons.Controls.Add(cancel);
        Controls.Add(fields);
        Controls.Add(buttons);
        AcceptButton = save;
        CancelButton = cancel;
    }
    public T Add<T>(string label, T input) where T : Control
    {
        fields.Controls.Add(new Label { Text = label, Width = 600, Height = 25 });
        input.Width = 590;
        fields.Controls.Add(input);
        tips.SetToolTip(input, label);
        return input;
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing)
            tips.Dispose();
        base.Dispose(disposing);
    }
}
