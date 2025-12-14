using FitnessHubAPI.Models;

namespace FitnessHubAPI.Repositories;

public interface ISessionRepository
{
    Task<List<Session>> GetAllAsync();
    Task<Session?> GetByIdAsync(int id);
    Task<Session> CreateAsync(Session session);
    Task<Session?> UpdateAsync(int id, Session session);
    Task<bool> DeleteAsync(int id);
    Task<List<Session>> GetByClientIdAsync(int clientId);
    Task<List<Session>> GetByInstructorIdAsync(int instructorId);
}

