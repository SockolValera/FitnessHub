using FitnessHubAPI.Data;
using FitnessHubAPI.Models;

namespace FitnessHubAPI.Repositories;

public class GearRepository : IGearRepository
{
    private readonly JsonDataService _dataService;
    private const string FileName = "gear.json";
    private List<Gear> _gear = new();
    private int _nextId = 1;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public GearRepository(JsonDataService dataService)
    {
        _dataService = dataService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _gear = await _dataService.LoadAsync<Gear>(FileName);
            if (_gear.Any())
            {
                _nextId = _gear.Max(e => e.Id) + 1;
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task SaveDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            await _dataService.SaveAsync(FileName, _gear);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Gear>> GetAllAsync()
    {
        await LoadDataAsync();
        return _gear.ToList();
    }

    public async Task<Gear?> GetByIdAsync(int id)
    {
        await LoadDataAsync();
        return _gear.FirstOrDefault(e => e.Id == id);
    }

    public async Task<Gear> CreateAsync(Gear gear)
    {
        await LoadDataAsync();
        gear.Id = _nextId++;
        _gear.Add(gear);
        await SaveDataAsync();
        return gear;
    }

    public async Task<Gear?> UpdateAsync(int id, Gear gear)
    {
        await LoadDataAsync();
        var existing = _gear.FirstOrDefault(e => e.Id == id);
        if (existing == null)
            return null;

        existing.Name = gear.Name;
        existing.GearType = gear.GearType;
        existing.Brand = gear.Brand;
        existing.PurchaseDate = gear.PurchaseDate;
        existing.Status = gear.Status;
        existing.LastMaintenanceDate = gear.LastMaintenanceDate;
        existing.Location = gear.Location;

        await SaveDataAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await LoadDataAsync();
        var gear = _gear.FirstOrDefault(e => e.Id == id);
        if (gear == null)
            return false;

        _gear.Remove(gear);
        await SaveDataAsync();
        return true;
    }

    public async Task<List<Gear>> GetByStatusAsync(GearStatus status)
    {
        await LoadDataAsync();
        return _gear.Where(e => e.Status == status).ToList();
    }
}

