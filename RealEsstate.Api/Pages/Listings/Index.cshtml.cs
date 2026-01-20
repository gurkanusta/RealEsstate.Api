using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealEsstate.Api.Models;
using RealEsstate.Api.Services;
using System.Text.Json;

namespace RealEsstate.Api.Pages.Listings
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

        public List<ListingDto> Listings { get; set; } = new();
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalItems / (double)PageSize);
        public string? SearchQuery { get; set; }
        public string? TypeFilter { get; set; }
        public string? CityFilter { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public async Task OnGetAsync(
            int page = 1,
            string? search = null,
            string? type = null,
            string? city = null,
            decimal? minPrice = null,
            decimal? maxPrice = null)
        {
            CurrentPage = page < 1 ? 1 : page;
            SearchQuery = search;
            TypeFilter = type;
            CityFilter = city;
            MinPrice = minPrice;
            MaxPrice = maxPrice;

            try
            {
                var queryParams = new List<string>
                {
                    $"page={CurrentPage}",
                    $"pageSize={PageSize}"
                };

                // Note: API doesn't support search parameter, will filter client-side
                if (!string.IsNullOrWhiteSpace(type))
                    queryParams.Add($"type={Uri.EscapeDataString(type)}");
                if (!string.IsNullOrWhiteSpace(city))
                    queryParams.Add($"city={Uri.EscapeDataString(city)}");
                if (minPrice.HasValue)
                    queryParams.Add($"minPrice={minPrice.Value}");
                if (maxPrice.HasValue)
                    queryParams.Add($"maxPrice={maxPrice.Value}");

                var endpoint = $"{ApiEndpoints.Listings.GetAll}?{string.Join("&", queryParams)}";
                var response = await _apiClient.GetJsonElementAsync(endpoint);

                if (response.HasValue)
                {
                    if (response.Value.TryGetProperty("items", out var items))
                    {
                        Listings = JsonSerializer.Deserialize<List<ListingDto>>(
                            items.GetRawText(),
                            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
                    }

                    if (response.Value.TryGetProperty("total", out var total))
                    {
                        TotalItems = total.GetInt32();
                    }
                }

                // Client-side filtering for search (API doesn't support search parameter)
                if (!string.IsNullOrWhiteSpace(search))
                {
                    var allListings = Listings.ToList();
                    Listings = allListings.Where(l =>
                        l.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        (l.Description != null && l.Description.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        l.City.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        l.District.Contains(search, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                    TotalItems = Listings.Count;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading listings");
            }
        }
    }
}
