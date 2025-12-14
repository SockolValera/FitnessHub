using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Sessions;

public class CreateModel : PageModel
{
    private readonly ISessionService _sessionService;

    public CreateModel(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [BindProperty]
    public SessionCreateDto Session { get; set; } = new();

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
            await _sessionService.CreateSessionAsync(Session);
            TempData["SuccessMessage"] = "Session scheduled successfully";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return Page();
    }
}

