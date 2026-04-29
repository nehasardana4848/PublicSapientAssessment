using System.Text.Json;
using PharmacyApp.Models;

namespace PharmacyApp.Services;

public class DataService
{
    private readonly string _medicinesPath;
    private readonly string _salesPath;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public DataService(IWebHostEnvironment env)
    {
        _medicinesPath = Path.Combine(env.ContentRootPath, "Data", "medicines.json");
        _salesPath = Path.Combine(env.ContentRootPath, "Data", "sales.json");
    }

    public List<Medicine> GetMedicines()
    {
        var json = File.ReadAllText(_medicinesPath);
        return JsonSerializer.Deserialize<List<Medicine>>(json, _jsonOptions) ?? new List<Medicine>();
    }

    public void SaveMedicines(List<Medicine> medicines)
    {
        var json = JsonSerializer.Serialize(medicines, _jsonOptions);
        File.WriteAllText(_medicinesPath, json);
    }

    public List<SaleRecord> GetSales()
    {
        var json = File.ReadAllText(_salesPath);
        return JsonSerializer.Deserialize<List<SaleRecord>>(json, _jsonOptions) ?? new List<SaleRecord>();
    }

    public void SaveSales(List<SaleRecord> sales)
    {
        var json = JsonSerializer.Serialize(sales, _jsonOptions);
        File.WriteAllText(_salesPath, json);
    }
}
