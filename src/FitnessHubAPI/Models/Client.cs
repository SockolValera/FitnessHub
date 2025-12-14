namespace FitnessHubAPI.Models;

/// <summary>
/// Модель клиента фитнес-центра
/// </summary>
public class Client
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string MembershipType { get; set; } = string.Empty;
    public DateTime JoinDate { get; set; }
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// Модель для создания нового клиента
/// </summary>
public class ClientCreateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string MembershipType { get; set; } = string.Empty;
}

/// <summary>
/// Модель для обновления данных клиента
/// </summary>
public class ClientUpdateDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? MembershipType { get; set; }
    public bool? IsActive { get; set; }
}

