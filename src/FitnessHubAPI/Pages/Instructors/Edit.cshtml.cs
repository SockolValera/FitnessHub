using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Instructors;

public class EditModel : PageModel
{
    private readonly IInstructorService _instructorService;

    public EditModel(IInstructorService instructorService)
    {
        _instructorService = instructorService;
    }

    [BindProperty]
    public InstructorUpdateDto Instructor { get; set; } = new();

    public Instructor? CurrentInstructor { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            CurrentInstructor = await _instructorService.GetInstructorByIdAsync(id);
            if (CurrentInstructor == null)
            {
                return RedirectToPage("Index");
            }

            Instructor.FirstName = CurrentInstructor.FirstName;
            Instructor.LastName = CurrentInstructor.LastName;
            Instructor.Email = CurrentInstructor.Email;
            Instructor.Phone = CurrentInstructor.Phone;
            Instructor.Specialization = CurrentInstructor.Specialization;
            Instructor.ExperienceYears = CurrentInstructor.ExperienceYears;
            Instructor.IsActive = CurrentInstructor.IsActive;
        }
        catch
        {
            return RedirectToPage("Index");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!ModelState.IsValid)
        {
            return await OnGetAsync(id);
        }

        try
        {
            var result = await _instructorService.UpdateInstructorAsync(id, Instructor);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Instructor updated successfully";
                return RedirectToPage("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Instructor not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return await OnGetAsync(id);
    }
}

