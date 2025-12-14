namespace FitnessHubAPI.Models;

/// <summary>
/// Статус оборудования
/// </summary>
public enum GearStatus
{
    Available,
    InUse,
    Maintenance,
    OutOfOrder
}

/// <summary>
/// Модель оборудования
/// </summary>
public class Gear
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string GearType { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public GearStatus Status { get; set; } = GearStatus.Available;
    public DateTime? LastMaintenanceDate { get; set; }
    public string Location { get; set; } = string.Empty;
}

/// <summary>
/// Модель для создания нового оборудования
/// </summary>
public class GearCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string GearType { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public DateTime PurchaseDate { get; set; }
    public string Location { get; set; } = string.Empty;
}

/// <summary>
/// Модель для обновления оборудования
/// </summary>
public class GearUpdateDto
{
    public string? Name { get; set; }
    public string? GearType { get; set; }
    public string? Brand { get; set; }
    public GearStatus? Status { get; set; }
    public DateTime? LastMaintenanceDate { get; set; }
    public string? Location { get; set; }
}

