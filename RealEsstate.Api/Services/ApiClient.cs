using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using RealEsstate.Api.DTOs;
using System.Text.Json.Serialization;

namespace RealEsstate.Api.Services
{
    public class ApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<ApiClient> _logger;

        public ApiClient(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor, ILogger<ApiClient> logger)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(ApiEndpoints.BaseUrl);
            _httpContextAccessor = httpContextAccessor;
            _logger = logger;
        }

        private void SetAuthHeader()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            var token = session?.GetString("jwt");
            
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization = 
                    new AuthenticationHeaderValue("Bearer", token);
            }
            else
            {
                _httpClient.DefaultRequestHeaders.Authorization = null;
            }
        }

        public async Task<T?> GetAsync<T>(string endpoint) where T : struct
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.GetAsync(endpoint);
                
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                
                _logger.LogWarning("API call failed: {StatusCode} - {Endpoint}", response.StatusCode, endpoint);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API: {Endpoint}", endpoint);
                return null;
            }
        }

        public async Task<T?> GetAsyncObject<T>(string endpoint) where T : class
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.GetAsync(endpoint);
                
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                
                _logger.LogWarning("API call failed: {StatusCode} - {Endpoint}", response.StatusCode, endpoint);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API: {Endpoint}", endpoint);
                return null;
            }
        }

        public async Task<JsonElement?> GetJsonElementAsync(string endpoint)
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.GetAsync(endpoint);
                
                if (response.IsSuccessStatusCode)
                {
                    using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
                    return doc.RootElement.Clone();
                }
                
                _logger.LogWarning("API call failed: {StatusCode} - {Endpoint}", response.StatusCode, endpoint);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API: {Endpoint}", endpoint);
                return null;
            }
        }

        public async Task<JsonElement?> PostJsonElementAsync(string endpoint, object? data = null)
        {
            try
            {
                SetAuthHeader();
                HttpResponseMessage response;
                
                if (data != null)
                {
                    response = await _httpClient.PostAsJsonAsync(endpoint, data);
                }
                else
                {
                    response = await _httpClient.PostAsync(endpoint, null);
                }
                
                if (response.IsSuccessStatusCode)
                {
                    using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
                    return doc.RootElement.Clone();
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("API call failed: {StatusCode} - {Endpoint} - {Error}", 
                    response.StatusCode, endpoint, errorContent);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API: {Endpoint}", endpoint);
                return null;
            }
        }

        public async Task<JsonElement?> PutJsonElementAsync(string endpoint, object data)
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.PutAsJsonAsync(endpoint, data);
                
                if (response.IsSuccessStatusCode)
                {
                    using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
                    return doc.RootElement.Clone();
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("API call failed: {StatusCode} - {Endpoint} - {Error}", 
                    response.StatusCode, endpoint, errorContent);
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API: {Endpoint}", endpoint);
                return null;
            }
        }

        public async Task<T?> PostAsync<T>(string endpoint, object? data = null)
        {
            try
            {
                SetAuthHeader();
                HttpResponseMessage response;
                
                if (data != null)
                {
                    response = await _httpClient.PostAsJsonAsync(endpoint, data);
                }
                else
                {
                    response = await _httpClient.PostAsync(endpoint, null);
                }
                
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("API call failed: {StatusCode} - {Endpoint} - {Error}", 
                    response.StatusCode, endpoint, errorContent);
                return default;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API: {Endpoint}", endpoint);
                return default;
            }
        }

        public async Task<T?> PutAsync<T>(string endpoint, object data)
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.PutAsJsonAsync(endpoint, data);
                
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<T>();
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("API call failed: {StatusCode} - {Endpoint} - {Error}", 
                    response.StatusCode, endpoint, errorContent);
                return default;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API: {Endpoint}", endpoint);
                return default;
            }
        }

        public async Task<bool> DeleteAsync(string endpoint)
        {
            try
            {
                SetAuthHeader();
                var response = await _httpClient.DeleteAsync(endpoint);
                
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("API call failed: {StatusCode} - {Endpoint} - {Error}", 
                    response.StatusCode, endpoint, errorContent);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calling API: {Endpoint}", endpoint);
                return false;
            }
        }
    }
}
