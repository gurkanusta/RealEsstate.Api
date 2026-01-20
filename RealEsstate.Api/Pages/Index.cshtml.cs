using Microsoft.AspNetCore.Mvc.RazorPages;
using RealEsstate.Api.DTOs;
using RealEsstate.Api.Models;
using RealEsstate.Api.Services;
using System.Text.Json;

namespace RealEsstate.Api.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly ILogger<IndexModel> _logger;

        public IndexModel(ApiClient apiClient, ILogger<IndexModel> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        public List<ListingDto> LatestListings { get; set; } = new();
        public int TotalListings { get; set; }
        public int ActiveListings { get; set; }
        public int RentListings { get; set; }
        public int SaleListings { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                var response = await _apiClient.GetJsonElementAsync(
                    $"{ApiEndpoints.Listings.GetAll}?page=1&pageSize=4");

                if (response.HasValue)
                {
                    if (response.Value.TryGetProperty("items", out var items))
                    {
                        LatestListings = JsonSerializer.Deserialize<List<ListingDto>>(
                            items.GetRawText(),
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                    }

                    if (response.Value.TryGetProperty("total", out var total))
                    {
                        TotalListings = total.GetInt32();
                    }
                }

                ActiveListings = TotalListings;
                RentListings = LatestListings.Count(l => l.Type == "Rent");
                SaleListings = LatestListings.Count(l => l.Type == "Sale");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading listings");
            }
        }
    }
}
