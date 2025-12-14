using Microsoft.AspNetCore.Mvc;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Controllers;

[ApiController]
[Route("api/v1/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Client>>> GetAllClients()
    {
        var clients = await _clientService.GetAllClientsAsync();
        return Ok(clients);
    }

    [HttpGet("active")]
    public async Task<ActionResult<List<Client>>> GetActiveClients()
    {
        var clients = await _clientService.GetActiveClientsAsync();
        return Ok(clients);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Client>> GetClient(int id)
    {
        try
        {
            var client = await _clientService.GetClientByIdAsync(id);
            if (client == null)
                return NotFound($"Client with ID {id} not found");
            return Ok(client);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Client>> CreateClient([FromBody] ClientCreateDto clientDto)
    {
        try
        {
            var client = await _clientService.CreateClientAsync(clientDto);
            return CreatedAtAction(nameof(GetClient), new { id = client.Id }, client);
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
    public async Task<ActionResult<Client>> UpdateClient(int id, [FromBody] ClientUpdateDto clientDto)
    {
        try
        {
            var client = await _clientService.UpdateClientAsync(id, clientDto);
            if (client == null)
                return NotFound($"Client with ID {id} not found");
            return Ok(client);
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
    public async Task<IActionResult> DeleteClient(int id)
    {
        try
        {
            var result = await _clientService.DeleteClientAsync(id);
            if (!result)
                return NotFound($"Client with ID {id} not found");
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<ActionResult<Client>> DeactivateClient(int id)
    {
        try
        {
            var client = await _clientService.DeactivateClientAsync(id);
            if (client == null)
                return NotFound($"Client with ID {id} not found");
            return Ok(client);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

