using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;

public partial class EmployeesView : UserControl
{
    
    public EmployeesView()
    {
        InitializeComponent();
    }


    //------------------------ny kode ------------------------


// Kaldes, når administratoren trykker på Tilføj.
    private async void CreateEmployee_Click(
        object? sender, RoutedEventArgs e)
    {
        // Kontrollerer, at vores DataContext er MainPageModel.
        if (DataContext is not MainPageModel viewModel)
        {
            return;
        }

        // Finder hovedvinduet, som EmployeesView befinder sig i.
        if (TopLevel.GetTopLevel(this) is not Window parentWindow)
        {
            return;
        }

        // Nulstiller indtastningsfelterne, inden vinduet åbnes.
        viewModel.ClearEmployeeFields();

        // Nulstiller statusbeskeden.
        viewModel.EmployeeStatus = "";

        // Opretter vores nye vindue.
        var createWindow = new CreateEmployeeWindow
        {
            // Genbruger den eksisterende ViewModel.
            DataContext = viewModel
        };

        try
        {
            // Åbner vinduet som en dialog.
            // Hovedvinduet kan ikke anvendes, før dialogen lukkes.
            await createWindow.ShowDialog(parentWindow);
        }
        finally
        {
            // Fjerner indtastede oplysninger, når dialogen lukkes.
            viewModel.ClearEmployeeFields();
        }
    }

    //------------------------------------------------


    //------------------------------------------------------------


// Midlertidig metode til opdatering af medarbejdere.
// Funktionaliteten implementeres senere.
    private void UpdateEmployee_Click(object? sender, RoutedEventArgs e)
    {
    
    }

    // Midlertidig metode til sletning af medarbejdere.
// Funktionaliteten implementeres senere.
    private void DeleteEmployee_Click(object? sender, RoutedEventArgs e)
    {
    
    }
    
}