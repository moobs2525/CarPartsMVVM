using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;

// Handles initialization and cancellation of the employee administration window.
public partial class CreateEmployeeWindow : Window
{
    
    public CreateEmployeeWindow()
    {
        InitializeComponent();
    }


    // Handles the cancel button event.
    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        // Validates the DataContext.
        if (DataContext is MainPageModel viewModel)
        {
            // Prevents cancellation while an employee command is running.
            if (viewModel.CreateEmployeeCommand.IsRunning ||
                viewModel.UpdateEmployeeCommand.IsRunning ||
                viewModel.DeleteEmployeeCommand.IsRunning)
            {
                return;
            }
        }

        // Closes the administration window.
        Close();
    }
}