using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Gear;

public class EditModel : PageModel
{
    private readonly IGearService _gearService;

    public EditModel(IGearService gearService)
    {
        _gearService = gearService;
    }

    [BindProperty]
    public GearUpdateDto Gear { get; set; } = new();

    public Models.Gear? CurrentGear { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            CurrentGear = await _gearService.GetGearByIdAsync(id);
            if (CurrentGear == null)
            {
                return RedirectToPage("Index");
            }

            Gear.Name = CurrentGear.Name;
            Gear.GearType = CurrentGear.GearType;
            Gear.Brand = CurrentGear.Brand;
            Gear.Status = CurrentGear.Status;
            Gear.Location = CurrentGear.Location;
            Gear.LastMaintenanceDate = CurrentGear.LastMaintenanceDate;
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
            var result = await _gearService.UpdateGearAsync(id, Gear);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Gear updated successfully";
                return RedirectToPage("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Gear not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return await OnGetAsync(id);
    }
}

