using System;
using System.IO;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Avalonia.Threading;
using ui_avalonia.ViewModels;
using ui_avalonia.Views;
using Optris.Icons.Avalonia;
using Optris.Icons.Avalonia.FontAwesome;

namespace ui_avalonia;

public partial class App : Application
{
    public override void Initialize()
    {
        // Bắt toàn bộ exception chưa được xử lý, ghi ra file để debug
        AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            WriteCrashLog("UnhandledException", e.ExceptionObject as Exception);

        Dispatcher.UIThread.UnhandledException += (s, e) =>
        {
            WriteCrashLog("UIThread.UnhandledException", e.Exception);
            e.Handled = true; // giữ app sống, không crash
        };

        AvaloniaXamlLoader.Load(this);
    }

    private static void WriteCrashLog(string source, Exception? ex)
    {
        try
        {
            var logPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "crash.log");
            var msg = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{source}]\n" +
                      $"{ex?.GetType().FullName}: {ex?.Message}\n" +
                      $"--- StackTrace ---\n{ex?.StackTrace}\n" +
                      $"--- InnerException ---\n{ex?.InnerException}\n\n";
            File.AppendAllText(logPath, msg);
        }
        catch { }
    }

    public override void OnFrameworkInitializationCompleted()
    {
        IconProvider.Current.Register<FontAwesomeIconProvider>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainWindowViewModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}