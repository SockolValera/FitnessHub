using FitnessHubAPI.Models;
using FitnessHubAPI.Repositories;

namespace FitnessHubAPI.Services;

public class GearService : IGearService
{
    private readonly IGearRepository _repository;

    public GearService(IGearRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Gear>> GetAllGearAsync()
    {
        return _repository.GetAllAsync();
    }

    public async Task<Gear?> GetGearByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Gear ID must be positive", nameof(id));

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Gear> CreateGearAsync(GearCreateDto gearDto)
    {
        if (gearDto.PurchaseDate > DateTime.Today)
            throw new ArgumentException("Purchase date cannot be in the future");

        var gear = new Gear
        {
            Name = gearDto.Name,
            GearType = gearDto.GearType,
            Brand = gearDto.Brand,
            PurchaseDate = gearDto.PurchaseDate,
            Status = GearStatus.Available,
            Location = gearDto.Location
        };

        return await _repository.CreateAsync(gear);
    }

    public async Task<Gear?> UpdateGearAsync(int id, GearUpdateDto gearDto)
    {
        if (id <= 0)
            throw new ArgumentException("Gear ID must be positive", nameof(id));

        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
            return null;

        if (!string.IsNullOrEmpty(gearDto.Name))
            existing.Name = gearDto.Name;
        if (!string.IsNullOrEmpty(gearDto.GearType))
            existing.GearType = gearDto.GearType;
        if (!string.IsNullOrEmpty(gearDto.Brand))
            existing.Brand = gearDto.Brand;
        if (gearDto.Status.HasValue)
            existing.Status = gearDto.Status.Value;
        if (gearDto.LastMaintenanceDate.HasValue)
            existing.LastMaintenanceDate = gearDto.LastMaintenanceDate;
        if (!string.IsNullOrEmpty(gearDto.Location))
            existing.Location = gearDto.Location;

        return await _repository.UpdateAsync(id, existing);
    }

    public async Task<bool> DeleteGearAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Gear ID must be positive", nameof(id));

        var gear = await _repository.GetByIdAsync(id);
        if (gear != null && gear.Status == GearStatus.InUse)
            throw new InvalidOperationException("Cannot delete gear that is currently in use");

        return await _repository.DeleteAsync(id);
    }

    public async Task<List<Gear>> GetAvailableGearAsync()
    {
        return await _repository.GetByStatusAsync(GearStatus.Available);
    }

    public Task<List<Gear>> GetGearByStatusAsync(GearStatus status)
    {
        return _repository.GetByStatusAsync(status);
    }

    public async Task<Gear?> ScheduleMaintenanceAsync(int id, DateTime maintenanceDate)
    {
        if (maintenanceDate < DateTime.Today)
            throw new ArgumentException("Maintenance date cannot be in the past");

        var updateDto = new GearUpdateDto
        {
            Status = GearStatus.Maintenance,
            LastMaintenanceDate = maintenanceDate
        };

        return await UpdateGearAsync(id, updateDto);
    }

    public async Task<Gear?> MarkAsAvailableAsync(int id)
    {
        var updateDto = new GearUpdateDto { Status = GearStatus.Available };
        return await UpdateGearAsync(id, updateDto);
    }
}

