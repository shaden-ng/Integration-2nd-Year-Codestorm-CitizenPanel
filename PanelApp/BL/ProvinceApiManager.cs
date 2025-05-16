using System.Net.Http.Headers;
using System.Text;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace PanelApp.BL;

public class ProvinceApiManager : IProvinceApiManager
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _apiKey;
    private readonly ILogger<ProvinceApiManager> _logger;
    
    public ProvinceApiManager(HttpClient httpClient, IConfiguration configuration, ILogger<ProvinceApiManager> logger)
    {
        _httpClient = httpClient;
        _baseUrl = configuration["AntwerpApi:BaseUrl"];
        _apiKey = configuration["AntwerpApi:ApiKey"];
        _logger = logger;
    }
    
    public async Task<string> GetCandidatesAsync()
    {
        var url = $"{_baseUrl}/users";
        _logger.LogInformation($"Requesting data from URL: {url}"); // Log the URL
        
        var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/users");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        
        var response = await _httpClient.SendAsync(request);
        if (!response.IsSuccessStatusCode)
        {
            var errorMessage = $"Failed to get data from {url}. Status code: {response.StatusCode}";
            _logger.LogError(errorMessage); // Log the error
            response.EnsureSuccessStatusCode(); // This will throw an exception
        }
        
        return await response.Content.ReadAsStringAsync();
    }

    public async Task<string> GetMunicipalityInhabitants(string url)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get, url);
        request.Headers.Add("apiKey", "c12dcff1-8e93-4650-94f3-bb7b824929be");

        var response = await _httpClient.SendAsync(request);

        var json = await response.Content.ReadAsStringAsync();
        var parsed = JsonNode.Parse(json);

        var result = parsed["value"]
    }
}