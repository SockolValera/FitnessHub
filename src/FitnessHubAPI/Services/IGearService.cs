using FitnessHubAPI.Models;

namespace FitnessHubAPI.Services;

public interface IGearService
{
    Task<List<Gear>> GetAllGearAsync();
    Task<Gear?> GetGearByIdAsync(int id);
    Task<Gear> CreateGearAsync(GearCreateDto gearDto);
    Task<Gear?> UpdateGearAsync(int id, GearUpdateDto gearDto);
    Task<bool> DeleteGearAsync(int id);
    Task<List<Gear>> GetAvailableGearAsync();
    Task<List<Gear>> GetGearByStatusAsync(GearStatus status);
    Task<Gear?> ScheduleMaintenanceAsync(int id, DateTime maintenanceDate);
    Task<Gear?> MarkAsAvailableAsync(int id);
}

