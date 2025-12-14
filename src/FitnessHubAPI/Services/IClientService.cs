using FitnessHubAPI.Models;

namespace FitnessHubAPI.Services;

public interface IClientService
{
    Task<List<Client>> GetAllClientsAsync();
    Task<Client?> GetClientByIdAsync(int id);
    Task<Client> CreateClientAsync(ClientCreateDto clientDto);
    Task<Client?> UpdateClientAsync(int id, ClientUpdateDto clientDto);
    Task<bool> DeleteClientAsync(int id);
    Task<List<Client>> GetActiveClientsAsync();
    Task<Client?> DeactivateClientAsync(int id);
}

