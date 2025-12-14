using FitnessHubAPI.Models;

namespace FitnessHubAPI.Services;

public interface ISessionService
{
    Task<List<Session>> GetAllSessionsAsync();
    Task<Session?> GetSessionByIdAsync(int id);
    Task<Session> CreateSessionAsync(SessionCreateDto sessionDto);
    Task<Session?> UpdateSessionAsync(int id, SessionUpdateDto sessionDto);
    Task<bool> DeleteSessionAsync(int id);
    Task<List<Session>> GetClientSessionsAsync(int clientId);
    Task<List<Session>> GetInstructorSessionsAsync(int instructorId);
}

