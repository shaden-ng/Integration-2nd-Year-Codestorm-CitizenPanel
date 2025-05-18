using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Primitives;

namespace PanelApp.BL;

public class GeoDataService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly string _apiKey;
    private readonly ILogger<GeoDataService> _logger;
    
    public GeoDataService(HttpClient httpClient, IConfiguration configuration, ILogger<GeoDataService> logger)
    {
        _httpClient = httpClient;
        _baseUrl = configuration["AntwerpApi:BaseUrl"];
        _apiKey = configuration["Incijfers:Apikey:Gemeente"];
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

    /*public async Task<string> GetMunicipalities()
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get, "https://provincies.incijfers.be/jiveservices/odata/GeoLevels('gemeente')/GeoItems");
        request.Headers.Add("apiKey", _apiKey);

        var response = await _httpClient.SendAsync(request);

        var json = await response.Content.ReadAsStringAsync();
        var parsed = JsonNode.Parse(json);

        Console.WriteLine(parsed);
        return null;
    }*/

    public async Task<List<(string, string)>> GetCodesFromProvinciesIncijfers(string url)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get, "https://provincies.incijfers.be/databank/selectiontableasjson.ashx?var=v9900_gebiedscode&geolevel=gemeente");
        var response = await _httpClient.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();
        var parse = JsonDocument.Parse(json);
        var rows = parse.RootElement.GetProperty("rows");   //We now have every row in the table.

        var returnList = new List<(string, string)>();  //The list we'll be returning

        foreach (var row in rows.EnumerateArray()) //For each entry, fill the list with only name and code.
        {
            returnList.Add((row[0].GetString(),row[2].GetString()));    //row[0] has name field, row[2] has code field
        }

        return returnList;
    }
    public async Task<List<(string,string)>> GetMunicipalities() //Returns municipality name and code (code is only used back-end)
    {
        var returnList = await GetCodesFromProvinciesIncijfers(
            "https://provincies.incijfers.be/databank/selectiontableasjson.ashx?var=v9900_gebiedscode&geolevel=gemeente");
        return returnList;
    }

    public async Task<List<(string, string)>> GetSubmunicipalities(string municipalityCode) //Returns every submunicipality of a municipality
    {
        var returnList = await GetCodesFromProvinciesIncijfers(
            $"https://provincies.incijfers.be/databank/selectiontableasjson.ashx?var=v9900_gebiedscode&geolevel=gemeente&geoitem={municipalityCode}&geosplit=deelgemeente"
        );
        return returnList;
    } 

    public async Task<string> GetMunicipality(string municipalityCode)
    {
        var url = new StringBuilder("https://provincies.incijfers.be/databank/selectiontableasjson.ashx?");
        url.Append("var=v1111a_tot_bevolking");//Totale bevolking
        url.Append(",v1111a_mannen");//Mannelijke bevolking
        url.Append(",v1111a_0_19");//Mensen onder 20 (jongeren)
        url.Append("&geolevel=gemeente&geoitem=");
        url.Append(municipalityCode);

        var request = new HttpRequestMessage(
            HttpMethod.Get, url.ToString());
        var response = await _httpClient.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();
        var parsed = JsonNode.Parse(json);

        return parsed.ToString();
    }
}