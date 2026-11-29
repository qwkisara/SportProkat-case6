#nullable enable
namespace SportProkat;

partial class Form1
{
    private System.ComponentModel.IContainer? components;
    protected override void Dispose(bool disposing)
    {
        if(disposing)components?.Dispose();
        base.Dispose(disposing);
    }
    private void InitializeComponent()
    {
        components=new System.ComponentModel.Container();
        AutoScaleMode=AutoScaleMode.Font;
        ClientSize=new Size(1200,800);
        StartPosition=FormStartPosition.CenterScreen;
        Name="Form1";
        Text="СпортПрокат";
    }
}
