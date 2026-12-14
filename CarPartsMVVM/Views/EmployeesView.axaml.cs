using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;
using System.Threading.Tasks;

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


// Kaldes, når administratoren trykker på Opdater.
    private async void UpdateEmployee_Click(
        object? sender, RoutedEventArgs e)
    {
        await OpenSelectedEmployeeWindowAsync();
        
    }


// Kaldes, når administratoren trykker på Slet.
    private async void DeleteEmployee_Click(
        object? sender, RoutedEventArgs e)
    {
        await OpenSelectedEmployeeWindowAsync();
    }
    // Åbner administrationsvinduet med oplysninger
// fra den valgte medarbejder i DataGrid.
    private async Task OpenSelectedEmployeeWindowAsync()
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

        // Overfører oplysninger fra den valgte medarbejder.
        // Hvis ingen medarbejder er valgt, åbnes vinduet ikke.
        if (!viewModel.LoadSelectedEmployeeFields())
        {
            return;
        }

        // Genbruger vores eksisterende CreateEmployeeWindow.
        var employeeWindow = new CreateEmployeeWindow
        {
            DataContext = viewModel
        };

        try
        {
            // Åbner vinduet som en dialog.
            await employeeWindow.ShowDialog(parentWindow);
        }
        finally
        {
            // Nulstiller oplysningerne, når vinduet lukkes.
            viewModel.ClearEmployeeFields();
        }
    }
    
}