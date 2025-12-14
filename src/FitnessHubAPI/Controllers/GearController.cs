using Microsoft.AspNetCore.Mvc;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Controllers;

[ApiController]
[Route("api/v1/gear")]
public class GearController : ControllerBase
{
    private readonly IGearService _gearService;

    public GearController(IGearService gearService)
    {
        _gearService = gearService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Gear>>> GetAllGear()
    {
        var gear = await _gearService.GetAllGearAsync();
        return Ok(gear);
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<Gear>>> GetAvailableGear()
    {
        var gear = await _gearService.GetAvailableGearAsync();
        return Ok(gear);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<List<Gear>>> GetGearByStatus(GearStatus status)
    {
        var gear = await _gearService.GetGearByStatusAsync(status);
        return Ok(gear);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Gear>> GetGear(int id)
    {
        try
        {
            var gear = await _gearService.GetGearByIdAsync(id);
            if (gear == null)
                return NotFound($"Gear with ID {id} not found");
            return Ok(gear);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Gear>> CreateGear([FromBody] GearCreateDto gearDto)
    {
        try
        {
            var gear = await _gearService.CreateGearAsync(gearDto);
            return CreatedAtAction(nameof(GetGear), new { id = gear.Id }, gear);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<Gear>> UpdateGear(int id, [FromBody] GearUpdateDto gearDto)
    {
        try
        {
            var gear = await _gearService.UpdateGearAsync(id, gearDto);
            if (gear == null)
                return NotFound($"Gear with ID {id} not found");
            return Ok(gear);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteGear(int id)
    {
        try
        {
            var result = await _gearService.DeleteGearAsync(id);
            if (!result)
                return NotFound($"Gear with ID {id} not found");
            return NoContent();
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

    [HttpPatch("{id}/maintenance")]
    public async Task<ActionResult<Gear>> ScheduleMaintenance(int id, [FromBody] DateTime maintenanceDate)
    {
        try
        {
            var gear = await _gearService.ScheduleMaintenanceAsync(id, maintenanceDate);
            if (gear == null)
                return NotFound($"Gear with ID {id} not found");
            return Ok(gear);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/available")]
    public async Task<ActionResult<Gear>> MarkAsAvailable(int id)
    {
        try
        {
            var gear = await _gearService.MarkAsAvailableAsync(id);
            if (gear == null)
                return NotFound($"Gear with ID {id} not found");
            return Ok(gear);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

