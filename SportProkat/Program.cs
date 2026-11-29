namespace SportProkat;

internal static class Program
{
    internal static AppContainer Container { get; } = new();

    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new Form1(Container));
    }
}
