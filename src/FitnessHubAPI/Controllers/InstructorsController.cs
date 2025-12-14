using Microsoft.AspNetCore.Mvc;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Controllers;

[ApiController]
[Route("api/v1/instructors")]
public class InstructorsController : ControllerBase
{
    private readonly IInstructorService _instructorService;

    public InstructorsController(IInstructorService instructorService)
    {
        _instructorService = instructorService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Instructor>>> GetAllInstructors()
    {
        var instructors = await _instructorService.GetAllInstructorsAsync();
        return Ok(instructors);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Instructor>> GetInstructor(int id)
    {
        try
        {
            var instructor = await _instructorService.GetInstructorByIdAsync(id);
            if (instructor == null)
                return NotFound($"Instructor with ID {id} not found");
            return Ok(instructor);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("specialization/{specialization}")]
    public async Task<ActionResult<List<Instructor>>> GetInstructorsBySpecialization(string specialization)
    {
        try
        {
            var instructors = await _instructorService.GetInstructorsBySpecializationAsync(specialization);
            return Ok(instructors);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<Instructor>> CreateInstructor([FromBody] InstructorCreateDto instructorDto)
    {
        try
        {
            var instructor = await _instructorService.CreateInstructorAsync(instructorDto);
            return CreatedAtAction(nameof(GetInstructor), new { id = instructor.Id }, instructor);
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
    public async Task<ActionResult<Instructor>> UpdateInstructor(int id, [FromBody] InstructorUpdateDto instructorDto)
    {
        try
        {
            var instructor = await _instructorService.UpdateInstructorAsync(id, instructorDto);
            if (instructor == null)
                return NotFound($"Instructor with ID {id} not found");
            return Ok(instructor);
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
    public async Task<IActionResult> DeleteInstructor(int id)
    {
        try
        {
            var result = await _instructorService.DeleteInstructorAsync(id);
            if (!result)
                return NotFound($"Instructor with ID {id} not found");
            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPatch("{id}/deactivate")]
    public async Task<ActionResult<Instructor>> DeactivateInstructor(int id)
    {
        try
        {
            var instructor = await _instructorService.DeactivateInstructorAsync(id);
            if (instructor == null)
                return NotFound($"Instructor with ID {id} not found");
            return Ok(instructor);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}

