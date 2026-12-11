namespace Lab07_AsyncLab;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Control.CheckForIllegalCrossThreadCalls = true;   // перевірка міжпотокового доступу вмикається явно (за замовчуванням лише під налагоджувачем)
        // аргумент --demo=<сценарій> потрібен лише для автоматичної зйомки екрана
        string? demo = args.FirstOrDefault(a => a.StartsWith("--demo="))?.Substring(7);
        Application.Run(new MainForm(demo));
    }
}
