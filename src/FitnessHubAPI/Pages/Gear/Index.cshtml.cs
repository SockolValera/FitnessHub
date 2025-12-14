using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Gear;

public class IndexModel : PageModel
{
    private readonly IGearService _gearService;

    public IndexModel(IGearService gearService)
    {
        _gearService = gearService;
    }

    public List<Models.Gear> GearList { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            GearList = await _gearService.GetAllGearAsync();
        }
        catch
        {
            GearList = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _gearService.DeleteGearAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Gear deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Gear not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error: {ex.Message}";
        }

        return RedirectToPage();
    }
}

