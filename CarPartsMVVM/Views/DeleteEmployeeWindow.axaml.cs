using Avalonia.Controls;
using Avalonia.Interactivity;

namespace CarPartsMVVM.Views;

public partial class DeleteEmployeeWindow : Window
{
    public DeleteEmployeeWindow()
    {
        InitializeComponent();
    }


    //--------------------------------------------------------

    // Kaldes, når administratoren trykker på Annuller.
    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        // Lukker vinduet og returnerer false.
        // Medarbejderen skal ikke slettes.
        Close(false);
    }


    //--------------------------------------------------------

    // Kaldes, når administratoren bekræfter sletningen.
    private void ConfirmDelete_Click(
        object? sender, RoutedEventArgs e)
    {
        // Lukker vinduet og returnerer true.
        // Administratoren har bekræftet sletningen.
        Close(true);
    }
}