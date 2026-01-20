using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealEsstate.Api.DTOs;
using RealEsstate.Api.Extensions;
using RealEsstate.Api.Models;
using RealEsstate.Api.Services;
using System.Text.Json;

namespace RealEsstate.Api.Pages.Listings
{
    public class EditModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly ILogger<EditModel> _logger;

        public EditModel(ApiClient apiClient, ILogger<EditModel> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        [BindProperty]
        public ListingFormModel Listing { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (!HttpContext.Session.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "You must be logged in to edit listings.";
                return RedirectToPage("/Login");
            }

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
                    var listingDto = JsonSerializer.Deserialize<ListingDto>(
                        response.Value.GetRawText(),
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (listingDto != null)
                    {
                        Listing = new ListingFormModel
                        {
                            Id = listingDto.Id,
                            Title = listingDto.Title,
                            Description = listingDto.Description,
                            Price = listingDto.Price,
                            Type = listingDto.Type,
                            City = listingDto.City,
                            District = listingDto.District,
                            ImageUrl = listingDto.ImageUrl,
                            IsActive = true
                        };
                    }
                    else
                    {
                        return NotFound();
                    }
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading listing {Id}", id);
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!HttpContext.Session.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "You must be logged in to edit listings.";
                return RedirectToPage("/Login");
            }

            if (!ModelState.IsValid || !Listing.Id.HasValue)
            {
                return Page();
            }

            try
            {
                var updateRequest = new ListingUpdateRequest
                {
                    Title = Listing.Title,
                    Description = Listing.Description,
                    Price = Listing.Price,
                    Type = Listing.Type,
                    City = Listing.City,
                    District = Listing.District,
                    ImageUrl = Listing.ImageUrl
                };

                var endpoint = string.Format(ApiEndpoints.Listings.Update, Listing.Id.Value);
                var response = await _apiClient.PutAsync<JsonElement>(endpoint, updateRequest);

                if (response.HasValue)
                {
                    TempData["SuccessMessage"] = "Listing updated successfully!";
                    return RedirectToPage("/Listings/Details", new { id = Listing.Id.Value });
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update listing. You may not have permission.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating listing {Id}", Listing.Id);
                ModelState.AddModelError("", "An error occurred while updating the listing.");
            }

            return Page();
        }
    }
}
