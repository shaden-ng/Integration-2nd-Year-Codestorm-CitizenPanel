namespace PanelApp.BL;

public interface IProvinceApiManager
{
    Task<string> GetCandidatesAsync();
}