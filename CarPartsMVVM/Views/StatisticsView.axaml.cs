using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;

// Handles the initialization and loading of the statistics view.
public partial class StatisticsView : UserControl
{
    // Initializes the view and its XAML components.
    public StatisticsView()
    {
        InitializeComponent();
    }

    // Loads statistics asynchronously when the view is loaded.
    protected override async void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);

        // Loads statistics only if no statistics years are available.
        if (DataContext is MainPageModel vm && vm.StatisticsYears.Count == 0)
            await vm.LoadStatisticsCommand.ExecuteAsync(null);
    }
}