using System.Xml;
using Microsoft.Maui.Controls;

namespace Counter;

public partial class CounterView : ContentView
{
    public CounterItem Counter { get; set; }

    public CounterView(CounterItem counter)
    {
        InitializeComponent();
        Counter = counter;

        NameLabel.Text = Counter.Name;
        ValueLabel.Text = Counter.Value.ToString();

        Counter.PropertyChanged += (sender, e) =>
        {
            if (e.PropertyName == nameof(Counter.Value))
            {
                ValueLabel.Text = Counter.Value.ToString();
            }
        };

        MinusButton.Clicked += (s, e) => Counter.Value--;
        PlusButton.Clicked += (s, e) => Counter.Value++;
    }
}