using FitnessHubAPI.Models;
using FitnessHubAPI.Repositories;

namespace FitnessHubAPI.Services;

public class InstructorService : IInstructorService
{
    private readonly IInstructorRepository _repository;

    public InstructorService(IInstructorRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Instructor>> GetAllInstructorsAsync()
    {
        return _repository.GetAllAsync();
    }

    public async Task<Instructor?> GetInstructorByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Instructor ID must be positive", nameof(id));

        return await _repository.GetByIdAsync(id);
    }

    public async Task<Instructor> CreateInstructorAsync(InstructorCreateDto instructorDto)
    {
        var existingInstructor = await _repository.GetByEmailAsync(instructorDto.Email);
        if (existingInstructor != null)
            throw new InvalidOperationException($"Instructor with email {instructorDto.Email} already exists");

        if (instructorDto.ExperienceYears < 0)
            throw new ArgumentException("Experience years cannot be negative");
        if (instructorDto.ExperienceYears > 50)
            throw new ArgumentException("Experience years cannot exceed 50");

        var instructor = new Instructor
        {
            FirstName = instructorDto.FirstName,
            LastName = instructorDto.LastName,
            Email = instructorDto.Email,
            Phone = instructorDto.Phone,
            Specialization = instructorDto.Specialization,
            ExperienceYears = instructorDto.ExperienceYears,
            HireDate = DateTime.Now,
            IsActive = true
        };

        return await _repository.CreateAsync(instructor);
    }

    public async Task<Instructor?> UpdateInstructorAsync(int id, InstructorUpdateDto instructorDto)
    {
        if (id <= 0)
            throw new ArgumentException("Instructor ID must be positive", nameof(id));

        var existingInstructor = await _repository.GetByIdAsync(id);
        if (existingInstructor == null)
            return null;

        if (!string.IsNullOrEmpty(instructorDto.Email) && instructorDto.Email != existingInstructor.Email)
        {
            var emailExists = await _repository.GetByEmailAsync(instructorDto.Email);
            if (emailExists != null)
                throw new InvalidOperationException($"Instructor with email {instructorDto.Email} already exists");
        }

        if (!string.IsNullOrEmpty(instructorDto.FirstName))
            existingInstructor.FirstName = instructorDto.FirstName;
        if (!string.IsNullOrEmpty(instructorDto.LastName))
            existingInstructor.LastName = instructorDto.LastName;
        if (!string.IsNullOrEmpty(instructorDto.Email))
            existingInstructor.Email = instructorDto.Email;
        if (!string.IsNullOrEmpty(instructorDto.Phone))
            existingInstructor.Phone = instructorDto.Phone;
        if (!string.IsNullOrEmpty(instructorDto.Specialization))
            existingInstructor.Specialization = instructorDto.Specialization;
        if (instructorDto.ExperienceYears.HasValue)
        {
            if (instructorDto.ExperienceYears.Value < 0 || instructorDto.ExperienceYears.Value > 50)
                throw new ArgumentException("Experience years must be between 0 and 50");
            existingInstructor.ExperienceYears = instructorDto.ExperienceYears.Value;
        }
        if (instructorDto.IsActive.HasValue)
            existingInstructor.IsActive = instructorDto.IsActive.Value;

        return await _repository.UpdateAsync(id, existingInstructor);
    }

    public async Task<bool> DeleteInstructorAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Instructor ID must be positive", nameof(id));

        return await _repository.DeleteAsync(id);
    }

    public async Task<List<Instructor>> GetInstructorsBySpecializationAsync(string specialization)
    {
        if (string.IsNullOrWhiteSpace(specialization))
            throw new ArgumentException("Specialization cannot be empty", nameof(specialization));

        return await _repository.GetBySpecializationAsync(specialization);
    }

    public async Task<Instructor?> DeactivateInstructorAsync(int id)
    {
        var updateDto = new InstructorUpdateDto { IsActive = false };
        return await UpdateInstructorAsync(id, updateDto);
    }
}

