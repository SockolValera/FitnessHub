namespace FitnessHubAPI.Models;

/// <summary>
/// Модель тренировочной сессии
/// </summary>
public class Session
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int? InstructorId { get; set; }
    public DateTime SessionDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string SessionType { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Модель для создания новой сессии
/// </summary>
public class SessionCreateDto
{
    public int ClientId { get; set; }
    public int? InstructorId { get; set; }
    public DateTime SessionDate { get; set; }
    public string StartTime { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string SessionType { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

/// <summary>
/// Модель для обновления сессии
/// </summary>
public class SessionUpdateDto
{
    public int? InstructorId { get; set; }
    public DateTime? SessionDate { get; set; }
    public string? StartTime { get; set; }
    public int? DurationMinutes { get; set; }
    public string? SessionType { get; set; }
    public string? Notes { get; set; }
}

