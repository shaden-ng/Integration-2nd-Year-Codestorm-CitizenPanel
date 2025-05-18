using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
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

    private async Task<List<(string, string)>> GetCodesFromProvinciesIncijfers(string url)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Get, url);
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

    public async Task<(int total,List<(string name,int male,int young)>)> GetSubmunicipalityDetails(List<string> municipalityCodes)
    {
        var url = new StringBuilder("https://provincies.incijfers.be/databank/selectiontableasjson.ashx?");
        url.Append("var=v1111a_tot_bevolking");//Totale bevolking
        url.Append(",v1111a_mannen");//Mannelijke bevolking
        url.Append(",v1111a_0_19");//Mensen onder 20 (jongeren)
        url.Append("&geolevel=deelgemeente&geoitem=");
        foreach (var code in municipalityCodes)
        {
            url.Append(code + ",");
        }

        var request = new HttpRequestMessage(
            HttpMethod.Get, url.ToString());
        var response = await _httpClient.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();
        var parsed = JsonDocument.Parse(json);
        var rows = parsed.RootElement.GetProperty("rows");

        int totalPopulation = 0;
        var returnedList = new List<(string, int, int)>();
        foreach (var row in rows.EnumerateArray())
        {
            string name = row[0].GetString();
            int malePop = Int32.Parse(row[3].GetString() ?? "0");
            int youngPop = Int32.Parse(row[4].GetString() ?? "0");
            totalPopulation += Int32.Parse(row[2].GetString() ?? "0"); //Heighten total population for later measurements
            returnedList.Add((name,malePop,youngPop));
        }
        return (totalPopulation,returnedList);
    }
}