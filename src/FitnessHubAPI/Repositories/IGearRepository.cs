using FitnessHubAPI.Models;

namespace FitnessHubAPI.Repositories;

public interface IGearRepository
{
    Task<List<Gear>> GetAllAsync();
    Task<Gear?> GetByIdAsync(int id);
    Task<Gear> CreateAsync(Gear gear);
    Task<Gear?> UpdateAsync(int id, Gear gear);
    Task<bool> DeleteAsync(int id);
    Task<List<Gear>> GetByStatusAsync(GearStatus status);
}

