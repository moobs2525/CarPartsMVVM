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
        // Kontrollerer, at vores DataContext er MainPageModel.
        if (DataContext is MainPageModel viewModel)
        {
            // Forhindrer lukning, mens en handling er i gang.
            if (viewModel.CreateEmployeeCommand.IsRunning ||
                viewModel.UpdateEmployeeCommand.IsRunning ||
                viewModel.DeleteEmployeeCommand.IsRunning)
            {
                return;
            }
        }

        // Lukker vinduet.
        Close();
    }
}