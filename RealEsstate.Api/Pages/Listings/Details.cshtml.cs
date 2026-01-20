using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealEsstate.Api.Extensions;
using RealEsstate.Api.Models;
using RealEsstate.Api.Services;
using System.Text.Json;

namespace RealEsstate.Api.Pages.Listings
{
    public class DetailsModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly ILogger<DetailsModel> _logger;

        public DetailsModel(ApiClient apiClient, ILogger<DetailsModel> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public ListingDto? Listing { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (id <= 0)
            {
                return NotFound();
            }

            try
            {
                var endpoint = string.Format(ApiEndpoints.Listings.GetById, id);
                var response = await _apiClient.GetJsonElementAsync(endpoint);

                if (response.HasValue)
                {
                    Listing = JsonSerializer.Deserialize<ListingDto>(
                        response.Value.GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }

                if (Listing == null)
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading listing {Id}", id);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            if (!HttpContext.Session.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "You must be logged in to delete listings.";
                return RedirectToPage("/Login");
            }

            try
            {
                var endpoint = string.Format(ApiEndpoints.Listings.Delete, id);
                var success = await _apiClient.DeleteAsync(endpoint);

                if (success)
                {
                    TempData["SuccessMessage"] = "Listing deleted successfully.";
                    return RedirectToPage("/Listings/Index");
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to delete listing. You may not have permission.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting listing {Id}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the listing.";
            }

            return RedirectToPage(new { id });
        }
    }
}
