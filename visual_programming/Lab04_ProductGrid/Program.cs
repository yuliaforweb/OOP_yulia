namespace Lab04_ProductGrid;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        // необов'язковий аргумент --demo=<сценарій> потрібен лише для автоматичної зйомки екрана
        string? demo = args.FirstOrDefault(a => a.StartsWith("--demo="))?.Substring(7);
        Application.Run(new MainForm(demo));
    }
}
