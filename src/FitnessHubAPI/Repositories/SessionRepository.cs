using FitnessHubAPI.Data;
using FitnessHubAPI.Models;

namespace FitnessHubAPI.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly JsonDataService _dataService;
    private const string FileName = "sessions.json";
    private List<Session> _sessions = new();
    private int _nextId = 1;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public SessionRepository(JsonDataService dataService)
    {
        _dataService = dataService;
        _ = LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            _sessions = await _dataService.LoadAsync<Session>(FileName);
            if (_sessions.Any())
            {
                _nextId = _sessions.Max(w => w.Id) + 1;
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private async Task SaveDataAsync()
    {
        await _semaphore.WaitAsync();
        try
        {
            await _dataService.SaveAsync(FileName, _sessions);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Session>> GetAllAsync()
    {
        await LoadDataAsync();
        return _sessions.ToList();
    }

    public async Task<Session?> GetByIdAsync(int id)
    {
        await LoadDataAsync();
        return _sessions.FirstOrDefault(w => w.Id == id);
    }

    public async Task<Session> CreateAsync(Session session)
    {
        await LoadDataAsync();
        session.Id = _nextId++;
        session.CreatedAt = DateTime.Now;
        _sessions.Add(session);
        await SaveDataAsync();
        return session;
    }

    public async Task<Session?> UpdateAsync(int id, Session session)
    {
        await LoadDataAsync();
        var existing = _sessions.FirstOrDefault(w => w.Id == id);
        if (existing == null)
            return null;

        existing.ClientId = session.ClientId;
        existing.InstructorId = session.InstructorId;
        existing.SessionDate = session.SessionDate;
        existing.StartTime = session.StartTime;
        existing.DurationMinutes = session.DurationMinutes;
        existing.SessionType = session.SessionType;
        existing.Notes = session.Notes;

        await SaveDataAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        await LoadDataAsync();
        var session = _sessions.FirstOrDefault(w => w.Id == id);
        if (session == null)
            return false;

        _sessions.Remove(session);
        await SaveDataAsync();
        return true;
    }

    public async Task<List<Session>> GetByClientIdAsync(int clientId)
    {
        await LoadDataAsync();
        return _sessions.Where(w => w.ClientId == clientId).ToList();
    }

    public async Task<List<Session>> GetByInstructorIdAsync(int instructorId)
    {
        await LoadDataAsync();
        return _sessions.Where(w => w.InstructorId == instructorId).ToList();
    }
}

