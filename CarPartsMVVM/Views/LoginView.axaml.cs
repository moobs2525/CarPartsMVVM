using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;

using CarPartsMVVM.ViewModels;


namespace CarPartsMVVM.Views;

public partial class Login : Window
{
    public Login()
    {
        InitializeComponent();
    }

    //
    public void ShowPage (Control page)
    {
        Content = page;
    }
    
    /*
    private async void LoginButton_OnClick(object? sender, RoutedEventArgs e) //
    {
        try
        {
            await App.Api.SendUsernameAsync(Username.Text, Password.Text );
            ShowPage(new MainPage());
            
        }
        catch
        {
            StatusText.Text = "Fejl i brugernavn eller kode";
        }
    }
    */
    
   
    // denne del skal slettes, det er for at springe login over
    private async void LoginButton_OnClick(
        object? sender,
        RoutedEventArgs e)
    {
        // Midlertidigt login til test under udvikling.
        // Det rigtige login genaktiveres senere.

#if DEBUG

        if (DataContext is MainPageModel viewModel)
        {
            // Opretter hovedsiden med vores eksisterende ViewModel.
            var mainPage = new MainPage
            {
                DataContext = viewModel
            };

            // Viser hovedsiden.
            ShowPage(mainPage);

            // Henter alle produkter fra API'et.
            await viewModel.LoadPostsAsync();
            await viewModel.LoadEmployeesAsync();
        }
        else
        {
            StatusText.Text = "ViewModel blev ikke fundet.";
        }

#else

    StatusText.Text = "Login er endnu ikke implementeret.";

#endif
    }
    
    // denne del skal også slettes det er for at spirnge logind over 
    
}
