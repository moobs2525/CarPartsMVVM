using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CarPartsMVVM.Views;

// --------Data til test/opbygnin af graf
public record StatistikPunkt(string Navn, double Vaerdi);
public partial class StatisticsView : UserControl
{
    //
    public StatisticsView()
    {
        InitializeComponent();
        
        // -------- Data til test/opbygning af statistik grafen
        StatistikListe.ItemsSource = new[]
        {
            new StatistikPunkt("Januar", 15),
            new StatistikPunkt("Februar", 19),
            new StatistikPunkt("Marts", 2),
            new  StatistikPunkt("April", 20),
            new  StatistikPunkt("Maj", 21),
            new  StatistikPunkt("Juni", 22),
            new  StatistikPunkt("Juli", 23),
            new  StatistikPunkt("August", 24),
            new  StatistikPunkt("September", 25),
            new  StatistikPunkt("Oktober", 26),
            new  StatistikPunkt("November", 27),
            new  StatistikPunkt("December", 28)
        };
    }
}


