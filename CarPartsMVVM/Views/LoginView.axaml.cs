using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;


namespace CarPartsMVVM.Views;

public partial class Login : Window
{
    public Login()
    {
        InitializeComponent();
    }

    private void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            VisSide(new MainPage());
        }
    }
}
