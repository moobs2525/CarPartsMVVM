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

    public void ShowPage (Control page)
    {
        Content = page;
    }

    private void LoginButton_OnClick(object? sender, RoutedEventArgs e)
    {
        try
        {
            ShowPage(new MainPage());
        }
        catch
        {
            StatusText.Text = "Fejl i brugernavn eller kode";
        }
    }
}
