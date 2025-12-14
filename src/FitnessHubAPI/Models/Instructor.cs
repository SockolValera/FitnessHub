namespace FitnessHubAPI.Models;

/// <summary>
/// Модель инструктора
/// </summary>
public class Instructor
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public DateTime HireDate { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Модель для создания нового инструктора
/// </summary>
public class InstructorCreateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
}

/// <summary>
/// Модель для обновления данных инструктора
/// </summary>
public class InstructorUpdateDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Specialization { get; set; }
    public int? ExperienceYears { get; set; }
    public bool? IsActive { get; set; }
}

