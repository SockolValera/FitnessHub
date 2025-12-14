using FitnessHubAPI.Models;

namespace FitnessHubAPI.Services;

public interface IInstructorService
{
    Task<List<Instructor>> GetAllInstructorsAsync();
    Task<Instructor?> GetInstructorByIdAsync(int id);
    Task<Instructor> CreateInstructorAsync(InstructorCreateDto instructorDto);
    Task<Instructor?> UpdateInstructorAsync(int id, InstructorUpdateDto instructorDto);
    Task<bool> DeleteInstructorAsync(int id);
    Task<List<Instructor>> GetInstructorsBySpecializationAsync(string specialization);
    Task<Instructor?> DeactivateInstructorAsync(int id);
}

