using FitnessHubAPI.Data;
using FitnessHubAPI.Models;

namespace FitnessHubAPI.Repositories;

public class ClientRepository : IClientRepository
{
    private readonly JsonDataService _dataService;
    private const string FileName = "clients.json";
    private List<Client> _clients = new();
    private int _nextId = 1;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public ClientRepository(JsonDataService dataService)
    {
        _dataService = dataService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _clients = await _dataService.LoadAsync<Client>(FileName);
            if (_clients.Any())
            {
                _nextId = _clients.Max(m => m.Id) + 1;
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
            await _dataService.SaveAsync(FileName, _clients);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Client>> GetAllAsync()
    {
        await LoadDataAsync();
        return _clients.ToList();
    }

    public async Task<Client?> GetByIdAsync(int id)
    {
        await LoadDataAsync();
        return _clients.FirstOrDefault(m => m.Id == id);
    }

    public async Task<Client?> GetByEmailAsync(string email)
    {
        await LoadDataAsync();
        return _clients.FirstOrDefault(m => m.Email == email);
    }

    public async Task<Client> CreateAsync(Client client)
    {
        await LoadDataAsync();
        client.Id = _nextId++;
        _clients.Add(client);
        await SaveDataAsync();
        return client;
    }

    public async Task<Client?> UpdateAsync(int id, Client client)
    {
        await LoadDataAsync();
        var existingClient = _clients.FirstOrDefault(m => m.Id == id);
        if (existingClient == null)
            return null;

        existingClient.FirstName = client.FirstName;
        existingClient.LastName = client.LastName;
        existingClient.Email = client.Email;
        existingClient.Phone = client.Phone;
        existingClient.DateOfBirth = client.DateOfBirth;
        existingClient.MembershipType = client.MembershipType;
        existingClient.IsActive = client.IsActive;

        await SaveDataAsync();
        return existingClient;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await LoadDataAsync();
        var client = _clients.FirstOrDefault(m => m.Id == id);
        if (client == null)
            return false;

        _clients.Remove(client);
        await SaveDataAsync();
        return true;
    }

    public async Task<List<Client>> GetActiveClientsAsync()
    {
        await LoadDataAsync();
        return _clients.Where(m => m.IsActive).ToList();
    }
}

