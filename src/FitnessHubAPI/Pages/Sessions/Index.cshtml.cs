using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Sessions;

public class IndexModel : PageModel
{
    private readonly ISessionService _sessionService;

    public IndexModel(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public List<Session> Sessions { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            Sessions = await _sessionService.GetAllSessionsAsync();
        }
        catch
        {
            Sessions = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _sessionService.DeleteSessionAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Session deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Session not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error: {ex.Message}";
        }

        return RedirectToPage();
    }
}

