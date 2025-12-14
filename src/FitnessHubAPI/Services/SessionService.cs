using FitnessHubAPI.Models;
using FitnessHubAPI.Repositories;

namespace FitnessHubAPI.Services;

public class SessionService : ISessionService
{
    private readonly ISessionRepository _sessionRepository;
    private readonly IClientRepository _clientRepository;
    private readonly IInstructorRepository _instructorRepository;

    public SessionService(
        ISessionRepository sessionRepository,
        IClientRepository clientRepository,
        IInstructorRepository instructorRepository)
    {
        _sessionRepository = sessionRepository;
        _clientRepository = clientRepository;
        _instructorRepository = instructorRepository;
    }

    public Task<List<Session>> GetAllSessionsAsync()
    {
        return _sessionRepository.GetAllAsync();
    }

    public async Task<Session?> GetSessionByIdAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Session ID must be positive", nameof(id));

        return await _sessionRepository.GetByIdAsync(id);
    }

    public async Task<Session> CreateSessionAsync(SessionCreateDto sessionDto)
    {
        var client = await _clientRepository.GetByIdAsync(sessionDto.ClientId);
        if (client == null)
            throw new InvalidOperationException($"Client with ID {sessionDto.ClientId} not found");

        if (!client.IsActive)
            throw new InvalidOperationException($"Client with ID {sessionDto.ClientId} is not active");

        if (sessionDto.InstructorId.HasValue)
        {
            var instructor = await _instructorRepository.GetByIdAsync(sessionDto.InstructorId.Value);
            if (instructor == null)
                throw new InvalidOperationException($"Instructor with ID {sessionDto.InstructorId} not found");
            if (!instructor.IsActive)
                throw new InvalidOperationException($"Instructor with ID {sessionDto.InstructorId} is not active");
        }

        if (sessionDto.SessionDate.Date < DateTime.Today)
            throw new ArgumentException("Cannot create session in the past");

        if (sessionDto.DurationMinutes < 15)
            throw new ArgumentException("Session duration must be at least 15 minutes");
        if (sessionDto.DurationMinutes > 180)
            throw new ArgumentException("Session duration cannot exceed 180 minutes");

        var session = new Session
        {
            ClientId = sessionDto.ClientId,
            InstructorId = sessionDto.InstructorId,
            SessionDate = sessionDto.SessionDate,
            StartTime = sessionDto.StartTime,
            DurationMinutes = sessionDto.DurationMinutes,
            SessionType = sessionDto.SessionType,
            Notes = sessionDto.Notes
        };

        return await _sessionRepository.CreateAsync(session);
    }

    public async Task<Session?> UpdateSessionAsync(int id, SessionUpdateDto sessionDto)
    {
        if (id <= 0)
            throw new ArgumentException("Session ID must be positive", nameof(id));

        var existingSession = await _sessionRepository.GetByIdAsync(id);
        if (existingSession == null)
            return null;

        if (sessionDto.InstructorId.HasValue)
        {
            var instructor = await _instructorRepository.GetByIdAsync(sessionDto.InstructorId.Value);
            if (instructor == null)
                throw new InvalidOperationException($"Instructor with ID {sessionDto.InstructorId} not found");
            if (!instructor.IsActive)
                throw new InvalidOperationException($"Instructor with ID {sessionDto.InstructorId} is not active");
        }

        if (sessionDto.SessionDate.HasValue)
            existingSession.SessionDate = sessionDto.SessionDate.Value;
        if (!string.IsNullOrEmpty(sessionDto.StartTime))
            existingSession.StartTime = sessionDto.StartTime;
        if (sessionDto.DurationMinutes.HasValue)
        {
            if (sessionDto.DurationMinutes.Value < 15 || sessionDto.DurationMinutes.Value > 180)
                throw new ArgumentException("Session duration must be between 15 and 180 minutes");
            existingSession.DurationMinutes = sessionDto.DurationMinutes.Value;
        }
        if (!string.IsNullOrEmpty(sessionDto.SessionType))
            existingSession.SessionType = sessionDto.SessionType;
        if (sessionDto.Notes != null)
            existingSession.Notes = sessionDto.Notes;
        if (sessionDto.InstructorId.HasValue)
            existingSession.InstructorId = sessionDto.InstructorId;

        return await _sessionRepository.UpdateAsync(id, existingSession);
    }

    public async Task<bool> DeleteSessionAsync(int id)
    {
        if (id <= 0)
            throw new ArgumentException("Session ID must be positive", nameof(id));

        return await _sessionRepository.DeleteAsync(id);
    }

    public async Task<List<Session>> GetClientSessionsAsync(int clientId)
    {
        if (clientId <= 0)
            throw new ArgumentException("Client ID must be positive", nameof(clientId));

        return await _sessionRepository.GetByClientIdAsync(clientId);
    }

    public async Task<List<Session>> GetInstructorSessionsAsync(int instructorId)
    {
        if (instructorId <= 0)
            throw new ArgumentException("Instructor ID must be positive", nameof(instructorId));

        return await _sessionRepository.GetByInstructorIdAsync(instructorId);
    }
}

