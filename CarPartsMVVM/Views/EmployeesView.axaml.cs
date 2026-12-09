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


// Kaldes, når administratoren trykker på Opdater.
    private async void UpdateEmployee_Click(
        object? sender, RoutedEventArgs e)
    {
        // Kontrollerer, at vores DataContext er MainPageModel.
        if (DataContext is not MainPageModel viewModel)
        {
            return;
        }

        // Kontrollerer, at der er valgt en medarbejder i DataGrid.
        if (viewModel.SelectedEmployee == null)
        {
            viewModel.EmployeeStatus = "Vælg en medarbejder først.";
            return;
        }

        // Finder hovedvinduet, som EmployeesView befinder sig i.
        if (TopLevel.GetTopLevel(this) is not Window parentWindow)
        {
            return;
        }

        // Nulstiller tidligere indtastede oplysninger.
        viewModel.ClearEmployeeFields();

        // Henter navn og brugernavn fra den valgte medarbejder.
        viewModel.EmployeeName =
            viewModel.SelectedEmployee._Name ?? "";

        viewModel.EmployeeUsername =
            viewModel.SelectedEmployee._Username ?? "";

        // Adgangskoden skal altid være tom, når vinduet åbnes.
        viewModel.EmployeePassword = "";

        // Nulstiller statusbeskeden.
        viewModel.EmployeeStatus = "";

        // Opretter vores redigeringsvindue.
        var updateWindow = new UpdateEmployeeWindow
        {
            // Genbruger vores eksisterende ViewModel.
            DataContext = viewModel
        };

        try
        {
            // Åbner vinduet som en dialog.
            await updateWindow.ShowDialog(parentWindow);
        }
        finally
        {
            // Nulstiller indtastningsfelterne, når vinduet lukkes.
            viewModel.ClearEmployeeFields();
        }
    }


    //------------------------------------------------------------
    

// Kaldes, når administratoren trykker på Slet.
    private async void DeleteEmployee_Click(
        object? sender, RoutedEventArgs e)
    {
        // Kontrollerer, at vores DataContext er MainPageModel.
        if (DataContext is not MainPageModel viewModel)
        {
            return;
        }

        // Kontrollerer, at der er valgt en medarbejder.
        if (viewModel.SelectedEmployee == null)
        {
            viewModel.EmployeeStatus = "Vælg en medarbejder først.";
            return;
        }

        // Finder hovedvinduet, som EmployeesView befinder sig i.
        if (TopLevel.GetTopLevel(this) is not Window parentWindow)
        {
            return;
        }

        // Opretter vores bekræftelsesvindue.
        var deleteWindow = new DeleteEmployeeWindow
        {
            // Genbruger vores eksisterende ViewModel.
            DataContext = viewModel
        };

        // Åbner vinduet og afventer administratorens svar.
        // True betyder, at sletningen er bekræftet.
        // False eller null betyder, at sletningen er annulleret.
        bool? confirmed =
            await deleteWindow.ShowDialog<bool?>(parentWindow);

        // Sletter kun medarbejderen, hvis administratoren
        // har bekræftet handlingen.
        if (confirmed == true)
        {
            // Kalder vores eksisterende command i ViewModel.
            await viewModel.DeleteEmployeeCommand.ExecuteAsync(null);
        }
    }
    
}