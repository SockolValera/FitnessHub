using FitnessHubAPI.Models;
using FitnessHubAPI.Repositories;

namespace FitnessHubAPI.Services;

public class ClientService : IClientService
{
    private readonly IClientRepository _repository;
    private readonly string[] _validMembershipTypes = { "Basic", "Premium", "VIP" };

    public ClientService(IClientRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Client>> GetAllClientsAsync()
    {
        return _repository.GetAllAsync();
    }

    public async Task<Client?> GetClientByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Client ID must be positive", nameof(id));

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Client> CreateClientAsync(ClientCreateDto clientDto)
    {
        var existingClient = await _repository.GetByEmailAsync(clientDto.Email);
        if (existingClient != null)
            throw new InvalidOperationException($"Client with email {clientDto.Email} already exists");

        if (!_validMembershipTypes.Contains(clientDto.MembershipType))
            throw new ArgumentException($"Invalid membership type. Must be one of: {string.Join(", ", _validMembershipTypes)}");

        var client = new Client
        {
            FirstName = clientDto.FirstName,
            LastName = clientDto.LastName,
            Email = clientDto.Email,
            Phone = clientDto.Phone,
            DateOfBirth = clientDto.DateOfBirth,
            MembershipType = clientDto.MembershipType,
            JoinDate = DateTime.Now,
            IsActive = true
        };

        return await _repository.CreateAsync(client);
    }

    public async Task<Client?> UpdateClientAsync(int id, ClientUpdateDto clientDto)
    {
        if (id <= 0)
            throw new ArgumentException("Client ID must be positive", nameof(id));

        var existingClient = await _repository.GetByIdAsync(id);
        if (existingClient == null)
            return null;

        if (!string.IsNullOrEmpty(clientDto.Email) && clientDto.Email != existingClient.Email)
        {
            var emailExists = await _repository.GetByEmailAsync(clientDto.Email);
            if (emailExists != null)
                throw new InvalidOperationException($"Client with email {clientDto.Email} already exists");
        }

        if (!string.IsNullOrEmpty(clientDto.FirstName))
            existingClient.FirstName = clientDto.FirstName;
        if (!string.IsNullOrEmpty(clientDto.LastName))
            existingClient.LastName = clientDto.LastName;
        if (!string.IsNullOrEmpty(clientDto.Email))
            existingClient.Email = clientDto.Email;
        if (!string.IsNullOrEmpty(clientDto.Phone))
            existingClient.Phone = clientDto.Phone;
        if (!string.IsNullOrEmpty(clientDto.MembershipType))
        {
            if (!_validMembershipTypes.Contains(clientDto.MembershipType))
                throw new ArgumentException($"Invalid membership type. Must be one of: {string.Join(", ", _validMembershipTypes)}");
            existingClient.MembershipType = clientDto.MembershipType;
        }
        if (clientDto.IsActive.HasValue)
            existingClient.IsActive = clientDto.IsActive.Value;

        return await _repository.UpdateAsync(id, existingClient);
    }

    public async Task<bool> DeleteClientAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Client ID must be positive", nameof(id));

        return await _repository.DeleteAsync(id);
    }

    public Task<List<Client>> GetActiveClientsAsync()
    {
        return _repository.GetActiveClientsAsync();
    }

    public async Task<Client?> DeactivateClientAsync(int id)
    {
        var updateDto = new ClientUpdateDto { IsActive = false };
        return await UpdateClientAsync(id, updateDto);
    }
}

