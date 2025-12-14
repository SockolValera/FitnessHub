using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Instructors;

public class CreateModel : PageModel
{
    private readonly IInstructorService _instructorService;

    public CreateModel(IInstructorService instructorService)
    {
        _instructorService = instructorService;
    }

    [BindProperty]
    public InstructorCreateDto Instructor { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            await _instructorService.CreateInstructorAsync(Instructor);
            TempData["SuccessMessage"] = "Instructor created successfully";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return Page();
    }
}

