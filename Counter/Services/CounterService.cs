using System.Collections.ObjectModel;
using System.Text.Json;

namespace Counter.Services;

public class CounterService
{
    private const string Key = "Counters";

    public void SaveCounters(ObservableCollection<CounterItem> counters)
    {
        var json = JsonSerializer.Serialize(counters);
        Preferences.Set(Key, json);
    }

    public ObservableCollection<CounterItem> LoadCounters()
    {
        var json = Preferences.Get(Key, "");
        if (string.IsNullOrEmpty(json))
        {
            return new ObservableCollection<CounterItem>();
        }

        var items = JsonSerializer.Deserialize<List<CounterItem>>(json);
        return new ObservableCollection<CounterItem>(items);
    }
}