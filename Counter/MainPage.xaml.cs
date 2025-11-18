using Microsoft.Maui.Controls;
using System.Collections.ObjectModel;
using Counter.Services;

namespace Counter;

public partial class MainPage : ContentPage
{
    private readonly CounterService _counterService = new CounterService();
    private ObservableCollection<CounterItem> _counters;

    public MainPage()
    {
        InitializeComponent();
        _counters = _counterService.LoadCounters();
        foreach (var counter in _counters)
        {
            var counterView = new CounterView(counter);
            CountersStack.Children.Insert(CountersStack.Children.Count - 1, counterView);
        }
    }

    private void OnAddCounterClicked(object sender, EventArgs e)
    {
        string name = CounterNameEntry.Text;

        if (string.IsNullOrWhiteSpace(name))
        {
            name = "Unnamed Counter";
        }

        var counter = new CounterItem { Name = name, Value = 0 };
        _counters.Add(counter);
        var counterView = new CounterView(counter);
        CountersStack.Children.Insert(CountersStack.Children.Count - 1, counterView);

        CounterNameEntry.Text = "";
        _counterService.SaveCounters(_counters);
    }
}