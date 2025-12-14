using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Clients;

public class EditModel : PageModel
{
    private readonly IClientService _clientService;

    public EditModel(IClientService clientService)
    {
        _clientService = clientService;
    }

    [BindProperty]
    public ClientUpdateDto Client { get; set; } = new();

    public Client? CurrentClient { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            CurrentClient = await _clientService.GetClientByIdAsync(id);
            if (CurrentClient == null)
            {
                return RedirectToPage("Index");
            }

            Client.FirstName = CurrentClient.FirstName;
            Client.LastName = CurrentClient.LastName;
            Client.Email = CurrentClient.Email;
            Client.Phone = CurrentClient.Phone;
            Client.MembershipType = CurrentClient.MembershipType;
            Client.IsActive = CurrentClient.IsActive;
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
            var result = await _clientService.UpdateClientAsync(id, Client);
            if (result != null)
            {
                TempData["SuccessMessage"] = "Client updated successfully";
                return RedirectToPage("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Client not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return await OnGetAsync(id);
    }
}

