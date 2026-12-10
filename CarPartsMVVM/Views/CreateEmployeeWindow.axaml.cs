using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;

public partial class CreateEmployeeWindow : Window
{
    public CreateEmployeeWindow()
    {
        InitializeComponent();
    }


    //--------------------------------------------------------

    // Kaldes, når administratoren trykker på Annuller.
    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        // Forhindrer lukning via Annuller,
        // mens en oprettelse er i gang.
        if (DataContext is MainPageModel viewModel &&
            viewModel.CreateEmployeeCommand.IsRunning)
        {
            return;
        }

        // Lukker vinduet.
        Close();
    }
}