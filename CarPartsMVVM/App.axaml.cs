using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CarPartsMVVM.Models;
using CarPartsMVVM.ViewModels;
using CarPartsMVVM.Views;

namespace CarPartsMVVM;

public partial class App : Application
{
    //public static ApiClient Api { get; } = new("http://localhost:5444"); //  Adresse til Web Api
    
    // Adresse til vores Web API.
// HTTPS anvendes, da vores authentication-cookie
// kræver en sikker forbindelse.
    public static ApiClient Api { get; } = new("https://localhost:7525");
    
    public static ApiClient Api { get; } = new("http://localhost:5444"); //  Adresse til Web Api 
    
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new Login
            {
                DataContext = new MainPageModel(),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}