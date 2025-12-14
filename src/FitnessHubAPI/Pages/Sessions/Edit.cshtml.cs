using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Sessions;

public class EditModel : PageModel
{
    private readonly ISessionService _sessionService;

    public EditModel(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    [BindProperty]
    public SessionUpdateDto Session { get; set; } = new();

    public Session? CurrentSession { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            CurrentSession = await _sessionService.GetSessionByIdAsync(id);
            if (CurrentSession == null)
            {
                return RedirectToPage("Index");
            }

            Session.InstructorId = CurrentSession.InstructorId;
            Session.SessionDate = CurrentSession.SessionDate;
            Session.StartTime = CurrentSession.StartTime;
            Session.DurationMinutes = CurrentSession.DurationMinutes;
            Session.SessionType = CurrentSession.SessionType;
            Session.Notes = CurrentSession.Notes;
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
            var result = await _sessionService.UpdateSessionAsync(id, Session);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Session updated successfully";
                return RedirectToPage("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Session not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return await OnGetAsync(id);
    }
}

