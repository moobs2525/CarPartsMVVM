using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;

public partial class UpdateEmployeeWindow : Window
{
    public UpdateEmployeeWindow()
    {
        InitializeComponent();
    }


    //--------------------------------------------------------

    // Kaldes, når administratoren trykker på Annuller.
    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        // Forhindrer lukning via Annuller,
        // mens en opdatering er i gang.
        if (DataContext is MainPageModel viewModel &&
            viewModel.UpdateEmployeeCommand.IsRunning)
        {
            return;
        }

        // Lukker vinduet.
        Close();
    }
}