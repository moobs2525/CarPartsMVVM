using System;
using System.Diagnostics.CodeAnalysis;
using Avalonia.Controls;
using Avalonia.Controls.Templates;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM;

/// <summary>
/// Given a view model, returns the corresponding view if possible.
/// </summary>
[RequiresUnreferencedCode(
    "Default implementation of ViewLocator involves reflection which may be trimmed away.",
    Url = "https://docs.avaloniaui.net/docs/concepts/view-locator")]
public class ViewLocator : IDataTemplate
{
    // Locates and creates the corresponding View for a ViewModel.
    public Control? Build(object? param)
    {
        if (param is null)
            return null;

        // Determines the View type based on the ViewModel name.
        var name = param.GetType().FullName!.Replace("ViewModel", "View", StringComparison.Ordinal);
        var type = Type.GetType(name);

        // Creates an instance of the View using reflection.
        if (type != null)
        {
            return (Control)Activator.CreateInstance(type)!;
        }

        // Displays a fallback message if the View cannot be found.
        return new TextBlock { Text = "Not Found: " + name };
    }

    // Determines whether the object is compatible with the ViewLocator.
    public bool Match(object? data)
    {
        return data is CommunityToolkit.Mvvm.ComponentModel.ObservableObject;
    }
}