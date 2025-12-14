using FitnessHubAPI.Data;
using FitnessHubAPI.Models;

namespace FitnessHubAPI.Repositories;

public class InstructorRepository : IInstructorRepository
{
    private readonly JsonDataService _dataService;
    private const string FileName = "instructors.json";
    private List<Instructor> _instructors = new();
    private int _nextId = 1;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public InstructorRepository(JsonDataService dataService)
    {
        _dataService = dataService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _instructors = await _dataService.LoadAsync<Instructor>(FileName);
            if (_instructors.Any())
            {
                _nextId = _instructors.Max(t => t.Id) + 1;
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
            await _dataService.SaveAsync(FileName, _instructors);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Instructor>> GetAllAsync()
    {
        await LoadDataAsync();
        return _instructors.ToList();
    }

    public async Task<Instructor?> GetByIdAsync(int id)
    {
        await LoadDataAsync();
        return _instructors.FirstOrDefault(t => t.Id == id);
    }

    public async Task<Instructor?> GetByEmailAsync(string email)
    {
        await LoadDataAsync();
        return _instructors.FirstOrDefault(t => t.Email == email);
    }

    public async Task<Instructor> CreateAsync(Instructor instructor)
    {
        await LoadDataAsync();
        instructor.Id = _nextId++;
        _instructors.Add(instructor);
        await SaveDataAsync();
        return instructor;
    }

    public async Task<Instructor?> UpdateAsync(int id, Instructor instructor)
    {
        await LoadDataAsync();
        var existing = _instructors.FirstOrDefault(t => t.Id == id);
        if (existing == null)
            return null;

        existing.FirstName = instructor.FirstName;
        existing.LastName = instructor.LastName;
        existing.Email = instructor.Email;
        existing.Phone = instructor.Phone;
        existing.Specialization = instructor.Specialization;
        existing.ExperienceYears = instructor.ExperienceYears;
        existing.IsActive = instructor.IsActive;

        await SaveDataAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await LoadDataAsync();
        var instructor = _instructors.FirstOrDefault(t => t.Id == id);
        if (instructor == null)
            return false;

        _instructors.Remove(instructor);
        await SaveDataAsync();
        return true;
    }

    public async Task<List<Instructor>> GetBySpecializationAsync(string specialization)
    {
        await LoadDataAsync();
        return _instructors.Where(t => t.Specialization.Equals(specialization, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}

