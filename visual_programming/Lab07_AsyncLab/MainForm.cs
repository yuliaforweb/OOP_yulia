using System.ComponentModel;
using System.Diagnostics;

namespace Lab07_AsyncLab;

// Стенд для порівняння способів виконання довгої операції без «заморожування» інтерфейсу
public class MainForm : Form
{
    private readonly RadioButton rbAsync = new() { Text = "async/await + Task.Run + Progress<T>", Checked = true, AutoSize = true };
    private readonly RadioButton rbWorker = new() { Text = "BackgroundWorker", AutoSize = true };
    private readonly RadioButton rbThread = new() { Text = "Thread + Invoke", AutoSize = true };
    private readonly RadioButton rbSync = new() { Text = "Синхронно в UI-потоці (для порівняння)", AutoSize = true };
    private readonly NumericUpDown numItems = new() { Minimum = 10, Maximum = 1000, Value = 60, Width = 80 };
    private readonly NumericUpDown numDelay = new() { Minimum = 5, Maximum = 1000, Value = 50, Width = 80 };
    private readonly Button btnStart = new() { Text = "Старт", BackColor = Color.FromArgb(198, 239, 206) };
    private readonly Button btnCancel = new() { Text = "Скасувати", BackColor = Color.FromArgb(255, 199, 206), Enabled = false };
    private readonly Button btnClick = new() { Text = "Клік-тест UI" };
    private readonly Button btnClear = new() { Text = "Очистити журнал" };
    private readonly Button btnCross = new() { Text = "Помилка міжпотокового доступу" };
    private readonly ProgressBar bar = new() { Minimum = 0, Maximum = 100 };
    private readonly Label lblPercent = new() { Name = "lblPercent", Text = "0 %", AutoSize = true };
    private readonly Label lblCount = new() { Text = "Оброблено: 0", AutoSize = true };
    private readonly Label lblTime = new() { Text = "Час: 0.0 с", AutoSize = true };
    private readonly Label lblEta = new() { Text = "Залишилось: -", AutoSize = true };
    private readonly ListBox log = new() { Font = new Font("Consolas", 9.5f), Dock = DockStyle.Fill, HorizontalScrollbar = true };
    private readonly ToolStripStatusLabel lblStatus = new() { Text = "Готово до запуску" };
    private readonly BackgroundWorker worker = new() { WorkerReportsProgress = true, WorkerSupportsCancellation = true };
    private CancellationTokenSource? cts;
    private volatile bool threadCancel;
    private int clicks;
    private readonly Stopwatch sw = new();
    private readonly string? demo;

    public MainForm(string? demo)
    {
        this.demo = demo;
        Text = "Асинхронність і багатопотоковість";
        ClientSize = new Size(820, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);
        BuildUi();
        worker.DoWork += Worker_DoWork;
        worker.ProgressChanged += (_, e) => ShowProgress(e.ProgressPercentage, (int)e.UserState!);
        worker.RunWorkerCompleted += (_, e) => Finish(e.Cancelled ? "BackgroundWorker: скасовано" : "BackgroundWorker: завершено", e.Cancelled);
        Shown += (_, _) => { Log("Програму запущено"); if (demo != null) RunDemo(); };
    }

    private void BuildUi()
    {
        var g1 = new GroupBox { Text = "Спосіб виконання", Bounds = new Rectangle(12, 8, 330, 130) };
        rbAsync.Location = new Point(12, 24); rbWorker.Location = new Point(12, 48);
        rbThread.Location = new Point(12, 72); rbSync.Location = new Point(12, 96);
        g1.Controls.AddRange(new Control[] { rbAsync, rbWorker, rbThread, rbSync });

        var g2 = new GroupBox { Text = "Параметри задачі", Bounds = new Rectangle(352, 8, 220, 130) };
        g2.Controls.Add(new Label { Text = "Кроків:", Location = new Point(12, 32), AutoSize = true });
        numItems.Location = new Point(110, 28);
        g2.Controls.Add(new Label { Text = "Затримка, мс:", Location = new Point(12, 70), AutoSize = true });
        numDelay.Location = new Point(110, 66);
        g2.Controls.AddRange(new Control[] { numItems, numDelay });

        var g3 = new GroupBox { Text = "Керування", Bounds = new Rectangle(582, 8, 226, 130) };
        btnStart.SetBounds(12, 24, 100, 30); btnCancel.SetBounds(118, 24, 100, 30);
        btnClick.SetBounds(12, 62, 100, 30); btnClear.SetBounds(118, 62, 100, 30);
        btnCross.SetBounds(12, 96, 206, 28);
        g3.Controls.AddRange(new Control[] { btnStart, btnCancel, btnClick, btnClear, btnCross });

        var g4 = new GroupBox { Text = "Прогрес", Bounds = new Rectangle(12, 146, 796, 90) };
        bar.SetBounds(12, 24, 700, 24);
        lblPercent.Location = new Point(724, 28);
        lblCount.Location = new Point(12, 60); lblTime.Location = new Point(200, 60); lblEta.Location = new Point(380, 60);
        g4.Controls.AddRange(new Control[] { bar, lblPercent, lblCount, lblTime, lblEta });

        var g5 = new GroupBox { Text = "Журнал (час, потік, подія)", Bounds = new Rectangle(12, 244, 796, 282) };
        log.Parent = g5; log.Bounds = new Rectangle(8, 22, 780, 252); log.Dock = DockStyle.None;

        var st = new StatusStrip();
        st.Items.Add(lblStatus);
        Controls.AddRange(new Control[] { g1, g2, g3, g4, g5, st });

        btnStart.Click += (_, _) => Start();
        btnCancel.Click += (_, _) => CancelRun();
        btnClick.Click += (_, _) => { clicks++; btnClick.Text = $"Клік-тест UI ({clicks})"; Log($"Клік по кнопці №{clicks}"); };
        btnClear.Click += (_, _) => log.Items.Clear();
        btnCross.Click += (_, _) => CrossThreadDemo();
    }

    private string Who() => Thread.CurrentThread.IsBackground || Thread.CurrentThread.IsThreadPoolThread
        ? $"[#{Environment.CurrentManagedThreadId} робочий]" : $"[#{Environment.CurrentManagedThreadId} UI]";

    // безпечний журнал: мітка часу й номер потоку фіксуються в потоці-відправнику, запис виконується в UI-потоці
    private void Log(string text)
    {
        string line = $"[{DateTime.Now:HH:mm:ss.fff}] {Who()} {text}";
        if (InvokeRequired) { BeginInvoke(new Action(() => AddLine(line))); return; }
        AddLine(line);
    }

    private void AddLine(string line)
    {
        log.Items.Add(line);
        log.TopIndex = log.Items.Count - 1;
    }

    private void SetRunning(bool run)
    {
        btnStart.Enabled = !run; btnCancel.Enabled = run;
        foreach (var r in new[] { rbAsync, rbWorker, rbThread, rbSync }) r.Enabled = !run;
        numItems.Enabled = numDelay.Enabled = !run;
    }

    private void ShowProgress(int percent, int done)
    {
        bar.Value = Math.Clamp(percent, 0, 100);
        lblPercent.Text = percent + " %";
        lblCount.Text = $"Оброблено: {done} з {numItems.Value}";
        double sec = sw.Elapsed.TotalSeconds;
        lblTime.Text = $"Час: {sec:0.0} с";
        if (done > 0)
        {
            double eta = sec / done * ((int)numItems.Value - done);
            lblEta.Text = $"Залишилось: {eta:0.0} с";
        }
        lblStatus.Text = $"Виконується... {percent} %";
    }

    private void Finish(string text, bool cancelled)
    {
        sw.Stop();
        SetRunning(false);
        lblEta.Text = "Залишилось: -";
        lblStatus.Text = cancelled ? "Операцію скасовано" : "Операцію завершено";
        Log(text + $" за {sw.Elapsed.TotalSeconds:0.0} с");
    }

    // ---------- запуск ----------
    private async void Start()
    {
        int n = (int)numItems.Value, delay = (int)numDelay.Value;
        bar.Value = 0; lblPercent.Text = "0 %";
        sw.Restart(); SetRunning(true);
        Log($"Старт: {n} кроків по {delay} мс");

        if (rbAsync.Checked)
        {
            cts = new CancellationTokenSource();
            var progress = new Progress<int>(d => ShowProgress(d * 100 / n, d));   // виконується в UI-потоці
            try
            {
                await Task.Run(() => Work(n, delay, cts.Token, d => ((IProgress<int>)progress).Report(d)));
                Finish("async/await: завершено", false);
            }
            catch (OperationCanceledException) { Finish("async/await: скасовано", true); }
        }
        else if (rbWorker.Checked)
        {
            worker.RunWorkerAsync(new[] { n, delay });
        }
        else if (rbThread.Checked)
        {
            threadCancel = false;
            var t = new Thread(() =>
            {
                for (int i = 1; i <= n && !threadCancel; i++)
                {
                    Thread.Sleep(delay);
                    int d = i;
                    BeginInvoke(new Action(() => ShowProgress(d * 100 / n, d)));
                    if (i == 1 || i % 40 == 0) Log($"Виконано крок {i}");
                }
                BeginInvoke(new Action(() => Finish(threadCancel ? "Thread: скасовано" : "Thread: завершено", threadCancel)));
            }) { IsBackground = true };
            t.Start();
            Log($"Потік створено, його номер #{t.ManagedThreadId}");
        }
        else
        {
            // навмисно блокуємо UI-потік: вікно «замерзає»
            for (int i = 1; i <= n; i++)
            {
                Thread.Sleep(delay);
                if (i % 10 == 0) ShowProgress(i * 100 / n, i);
            }
            ShowProgress(100, n);
            Finish("Синхронне виконання: завершено (інтерфейс не реагував)", false);
        }
    }

    private void Work(int n, int delay, CancellationToken token, Action<int> report)
    {
        for (int i = 1; i <= n; i++)
        {
            token.ThrowIfCancellationRequested();
            Thread.Sleep(delay);
            report(i);
            if (i == 1 || i % 40 == 0) Log($"Виконано крок {i}");
        }
    }

    private void Worker_DoWork(object? sender, DoWorkEventArgs e)
    {
        var a = (int[])e.Argument!;
        for (int i = 1; i <= a[0]; i++)
        {
            if (worker.CancellationPending) { e.Cancel = true; return; }
            Thread.Sleep(a[1]);
            worker.ReportProgress(i * 100 / a[0], i);
            if (i == 1 || i % 40 == 0) Log($"Виконано крок {i}");
        }
    }

    private void CancelRun()
    {
        Log("Запит на скасування");
        cts?.Cancel();
        threadCancel = true;
        if (worker.IsBusy) worker.CancelAsync();
    }

    // показує, що звернення до елемента з іншого потоку без Invoke неприпустиме
    private void CrossThreadDemo()
    {
        var t = new Thread(() =>
        {
            try { lblPercent.Text = "x"; }
            catch (InvalidOperationException ex)
            {
                BeginInvoke(new Action(() =>
                {
                    Log("Виняток " + ex.GetType().Name + ":");
                    string m = ex.Message;
                    for (int k = 0; k < m.Length; k += 88) Log("    " + m.Substring(k, Math.Min(88, m.Length - k)));
                }));
            }
        }) { IsBackground = true };
        t.Start();
    }

    private async void RunDemo()
    {
        await Task.Delay(600);
        if (demo == "start") return;
        numItems.Value = 200; numDelay.Value = 50;
        if (demo == "async" || demo == "click" || demo == "cancel")
        {
            Start();
            await Task.Delay(1200);
            if (demo == "click") { btnClick.PerformClick(); btnClick.PerformClick(); btnClick.PerformClick(); await Task.Delay(400); }
            if (demo == "cancel") { btnCancel.PerformClick(); await Task.Delay(500); }
        }
        else if (demo == "worker") { rbWorker.Checked = true; Start(); await Task.Delay(1500); btnClick.PerformClick(); btnClick.PerformClick(); await Task.Delay(300); }
        else if (demo == "thread") { rbThread.Checked = true; Start(); await Task.Delay(1800); }
        else if (demo == "done") { numItems.Value = 20; numDelay.Value = 40; Start(); await Task.Delay(2200); }
        else if (demo == "cross") { btnCross.PerformClick(); await Task.Delay(600); }
    }
}
