using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using AvaloniaApplication2.Models;

namespace AvaloniaApplication2.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public List<PurchaseItem>? PurchaseItems { get; set; }
    JsonSerializerOptions opt = new JsonSerializerOptions
    {
        DefaultIgnoreCondition =
            System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        ReferenceHandler = ReferenceHandler.Preserve,
    };
    
    public void LoadFromFile()
    {
        using (var fs = File.OpenRead("purchases.json"))
        {
            PurchaseItems = JsonSerializer.Deserialize<List<PurchaseItem>>(fs, opt);
        }
    }

    public void SaveToFile()
    {
        using (var fs = File.Create("purchases.json"))
        {
            JsonSerializer.Serialize(fs, PurchaseItems, opt);
        }
    }
}