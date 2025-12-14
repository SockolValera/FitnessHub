using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Instructors;

public class IndexModel : PageModel
{
    private readonly IInstructorService _instructorService;

    public IndexModel(IInstructorService instructorService)
    {
        _instructorService = instructorService;
    }

    public List<Instructor> Instructors { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            Instructors = await _instructorService.GetAllInstructorsAsync();
        }
        catch
        {
            Instructors = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _instructorService.DeleteInstructorAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Instructor deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Instructor not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error: {ex.Message}";
        }

        return RedirectToPage();
    }
}

