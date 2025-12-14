using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FitnessHubAPI.Models;
using FitnessHubAPI.Services;

namespace FitnessHubAPI.Pages.Clients;

public class CreateModel : PageModel
{
    private readonly IClientService _clientService;

    public CreateModel(IClientService clientService)
    {
        _clientService = clientService;
    }

    [BindProperty]
    public ClientCreateDto Client { get; set; } = new();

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
            await _clientService.CreateClientAsync(Client);
            TempData["SuccessMessage"] = "Client created successfully";
            return RedirectToPage("Index");
        }
        catch (Exception ex)
        {
            TempData["ErrorMessage"] = ex.Message;
        }

        return Page();
    }
}

