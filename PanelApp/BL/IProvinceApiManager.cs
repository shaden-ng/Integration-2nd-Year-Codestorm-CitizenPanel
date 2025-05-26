namespace PanelApp.BL;

public interface IProvinceApiManager
{
    Task<string> GetCandidatesAsync();
    Task<List<(string,string)>> GetMunicipalities();
    Task<string> GetMunicipality(string municipalityKey);
}