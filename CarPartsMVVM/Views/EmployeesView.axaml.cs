using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;
using System.Threading.Tasks;

namespace CarPartsMVVM.Views;

// Handles employee administration and dialog navigation.
public partial class EmployeesView : UserControl
{
    
    public EmployeesView()
    {
        InitializeComponent();
    }


    // Opens the dialog for creating a new employee.
    private async void CreateEmployee_Click(
        object? sender, RoutedEventArgs e)
    {
        // Validates the DataContext and parent window.
        if (DataContext is not MainPageModel viewModel)
        {
            return;
        }

        if (TopLevel.GetTopLevel(this) is not Window parentWindow)
        {
            return;
        }

        // Resets employee fields and status before opening the dialog.
        viewModel.ClearEmployeeFields();

        viewModel.EmployeeStatus = "";

        // Creates the dialog using the existing ViewModel.
        var createWindow = new CreateEmployeeWindow
        {
            DataContext = viewModel
        };

        try
        {
            // Opens the window as a modal dialog.
            await createWindow.ShowDialog(parentWindow);
        }
        finally
        {
            // Clears employee fields when the dialog closes.
            viewModel.ClearEmployeeFields();
        }
    }


    // Handles the update employee action.
    private async void UpdateEmployee_Click(
        object? sender, RoutedEventArgs e)
    {
        await OpenSelectedEmployeeWindowAsync();
    }


    // Handles the delete employee action.
    private async void DeleteEmployee_Click(
        object? sender, RoutedEventArgs e)
    {
        await OpenSelectedEmployeeWindowAsync();
    }


    // Opens the administration dialog for the selected employee.
    private async Task OpenSelectedEmployeeWindowAsync()
    {
        // Validates the DataContext and parent window.
        if (DataContext is not MainPageModel viewModel)
        {
            return;
        }

        if (TopLevel.GetTopLevel(this) is not Window parentWindow)
        {
            return;
        }

        // Loads the selected employee's data before opening the dialog.
        if (!viewModel.LoadSelectedEmployeeFields())
        {
            return;
        }

        // Reuses the employee administration window and existing ViewModel.
        var employeeWindow = new CreateEmployeeWindow
        {
            DataContext = viewModel
        };

        try
        {
            // Opens the window as a modal dialog.
            await employeeWindow.ShowDialog(parentWindow);
        }
        finally
        {
            // Clears employee fields when the dialog closes.
            viewModel.ClearEmployeeFields();
        }
    }
}