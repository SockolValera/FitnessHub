using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Gear;

public class CreateModel : PageModel
{
    private readonly IGearService _gearService;

    public CreateModel(IGearService gearService)
    {
        _gearService = gearService;
    }

    [BindProperty]
    public GearCreateDto Gear { get; set; } = new();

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
            await _gearService.CreateGearAsync(Gear);
            TempData["SuccessMessage"] = "Gear created successfully";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return Page();
    }
}

