using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RealEsstate.Api.DTOs;
using RealEsstate.Api.Extensions;
using RealEsstate.Api.Models;
using RealEsstate.Api.Services;
using System.Text.Json;

namespace RealEsstate.Api.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ApiClient _apiClient;
        private readonly ILogger<LoginModel> _logger;

        public LoginModel(ApiClient apiClient, ILogger<LoginModel> logger)
        {
            _apiClient = apiClient;
            _logger = logger;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Email and password are required.";
                return Page();
            }

            try
            {
                var loginRequest = new LoginRequest
                {
                    Email = Email,
                    Password = Password
                };

                var jsonResponse = await _apiClient.PostJsonElementAsync(
                    ApiEndpoints.Auth.Login, loginRequest);

                if (jsonResponse.HasValue)
                {
                    if (jsonResponse.Value.TryGetProperty("token", out var tokenElement))
                    {
                        var token = tokenElement.GetString();
                        if (!string.IsNullOrEmpty(token))
                        {
                            HttpContext.Session.SetJwtToken(token);
                            TempData["SuccessMessage"] = "Login successful!";
                            return RedirectToPage("/Listings/Index");
                        }
                    }
                }

                ErrorMessage = "Invalid email or password.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error");
                ErrorMessage = "An error occurred. Please try again.";
            }

            return Page();
        }
    }
}
