using System.Text.Json;

namespace FitnessHubAPI.Data;

public class JsonDataService
{
    private readonly string _dataDirectory;
    private readonly JsonSerializerOptions _jsonOptions;

    public JsonDataService()
    {
        _dataDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data");
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        // Ensure data directory exists
        if (!Directory.Exists(_dataDirectory))
        {
            Directory.CreateDirectory(_dataDirectory);
        }
    }

    public async Task<List<T>> LoadAsync<T>(string fileName) where T : class
    {
        var filePath = Path.Combine(_dataDirectory, fileName);
        
        if (!File.Exists(filePath))
        {
            return new List<T>();
        }

        try
        {
            var json = await File.ReadAllTextAsync(filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<T>();
            }
            
            var items = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);
            return items ?? new List<T>();
        }
        catch
        {
            return new List<T>();
        }
    }

    public async Task<bool> SaveAsync<T>(string fileName, List<T> items) where T : class
    {
        try
        {
            var filePath = Path.Combine(_dataDirectory, fileName);
            var json = JsonSerializer.Serialize(items, _jsonOptions);
            await File.WriteAllTextAsync(filePath, json);
            return true;
        }
        catch
        {
            return false;
        }
    }
}

