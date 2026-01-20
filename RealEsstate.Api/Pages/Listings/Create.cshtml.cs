using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealEsstate.Api.DTOs;
using RealEsstate.Api.Extensions;
using RealEsstate.Api.Models;
using RealEsstate.Api.Services;
using System.Text.Json;

namespace RealEsstate.Api.Pages.Listings
{
    public class CreateModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly ILogger<CreateModel> _logger;

        public CreateModel(ApiClient apiClient, ILogger<CreateModel> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        [BindProperty]
        public ListingFormModel Listing { get; set; } = new();

        public IActionResult OnGet()
        {
            if (!HttpContext.Session.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "You must be logged in to create listings.";
                return RedirectToPage("/Login");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!HttpContext.Session.IsAuthenticated())
            {
                TempData["ErrorMessage"] = "You must be logged in to create listings.";
                return RedirectToPage("/Login");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var createRequest = new ListingCreateRequest
                {
                    Title = Listing.Title,
                    Description = Listing.Description,
                    Price = Listing.Price,
                    Type = Listing.Type,
                    City = Listing.City,
                    District = Listing.District,
                    ImageUrl = Listing.ImageUrl
                };

                var response = await _apiClient.PostJsonElementAsync(
                    ApiEndpoints.Listings.Create, createRequest);

                if (response.HasValue)
                {
                    TempData["SuccessMessage"] = "Listing created successfully!";
                    return RedirectToPage("/Listings/Index");
                }
                
                ModelState.AddModelError("", "Failed to create listing. Please try again.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating listing");
                ModelState.AddModelError("", "An error occurred while creating the listing.");
            }

            return Page();
        }
    }
}
