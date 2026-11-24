using CommunityToolkit.Mvvm.ComponentModel;

namespace CarPartsMVVM.ViewModels;

public partial class MainPageModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}