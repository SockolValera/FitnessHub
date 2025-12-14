using FitnessHubAPI.Models;

namespace FitnessHubAPI.Repositories;

public interface IInstructorRepository
{
    Task<List<Instructor>> GetAllAsync();
    Task<Instructor?> GetByIdAsync(int id);
    Task<Instructor?> GetByEmailAsync(string email);
    Task<Instructor> CreateAsync(Instructor instructor);
    Task<Instructor?> UpdateAsync(int id, Instructor instructor);
    Task<bool> DeleteAsync(int id);
    Task<List<Instructor>> GetBySpecializationAsync(string specialization);
}

