using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Markup.Xaml;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;


public partial class StatisticsView : UserControl
{
    //
    public StatisticsView()
    {
        InitializeComponent();
    }
    
    protected override async void OnLoaded(RoutedEventArgs e)   
    {                                                           
        base.OnLoaded(e);                                       
        if (DataContext is MainPageModel vm && vm.StatistikAar.Count == 0)                                 
            await vm.LoadStatisticsCommand.ExecuteAsync(null);  
    }
}


