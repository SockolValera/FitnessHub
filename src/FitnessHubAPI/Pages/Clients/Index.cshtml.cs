using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Clients;

public class IndexModel : PageModel
{
    private readonly IClientService _clientService;

    public IndexModel(IClientService clientService)
    {
        _clientService = clientService;
    }

    public List<Client> Clients { get; set; } = new();

    public async Task OnGetAsync()
    {
        try
        {
            Clients = await _clientService.GetAllClientsAsync();
        }
        catch
        {
            Clients = new();
        }
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        try
        {
            var result = await _clientService.DeleteClientAsync(id);
            if (result)
            {
                TempData["SuccessMessage"] = "Client deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Client not found";
            }
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = $"Error: {ex.Message}";
        }

        return RedirectToPage();
    }
}

