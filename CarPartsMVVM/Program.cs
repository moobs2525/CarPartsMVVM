using Avalonia;
using System;

namespace CarPartsMVVM;

// Entry point for the Avalonia desktop application.
sealed class Program
{
    // Starts the application with the classic desktop lifetime.
    // Avoid using Avalonia APIs before initialization is complete.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Configures Avalonia and supports the visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}