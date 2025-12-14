using Microsoft.AspNetCore.Mvc;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Controllers;

[ApiController]
[Route("api/v1/sessions")]
public class SessionsController : ControllerBase
{
    private readonly ISessionService _sessionService;

    public SessionsController(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Session>>> GetAllSessions()
    {
        var sessions = await _sessionService.GetAllSessionsAsync();
        return Ok(sessions);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Session>> GetSession(int id)
    {
        try
        {
            var session = await _sessionService.GetSessionByIdAsync(id);
            if (session == null)
                return NotFound($"Session with ID {id} not found");
            return Ok(session);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("client/{clientId}")]
    public async Task<ActionResult<List<Session>>> GetClientSessions(int clientId)
    {
        try
        {
            var sessions = await _sessionService.GetClientSessionsAsync(clientId);
            return Ok(sessions);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("instructor/{instructorId}")]
    public async Task<ActionResult<List<Session>>> GetInstructorSessions(int instructorId)
    {
        try
        {
            var sessions = await _sessionService.GetInstructorSessionsAsync(instructorId);
            return Ok(sessions);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Session>> CreateSession([FromBody] SessionCreateDto sessionDto)
    {
        try
        {
            var session = await _sessionService.CreateSessionAsync(sessionDto);
            return CreatedAtAction(nameof(GetSession), new { id = session.Id }, session);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Session>> UpdateSession(int id, [FromBody] SessionUpdateDto sessionDto)
    {
        try
        {
            var session = await _sessionService.UpdateSessionAsync(id, sessionDto);
            if (session == null)
                return NotFound($"Session with ID {id} not found");
            return Ok(session);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSession(int id)
    {
        try
        {
            var result = await _sessionService.DeleteSessionAsync(id);
            if (!result)
                return NotFound($"Session with ID {id} not found");
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

