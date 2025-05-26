using System.Text.Json;
using PanelApp.BL;
using PanelApp.BL.Domain.User;
using PanelApp.DAL.EF;

namespace PanelApp.UI.Web;

public class CandidateDataSeeder
{
    private readonly IProvinceApiManager _apiManager;
    private readonly PanelAppDbContext _context;
    
    public CandidateDataSeeder(IProvinceApiManager apiManager, PanelAppDbContext context)
    {
        _apiManager = apiManager;
        _context = context;
    }

    public async Task SeedCandidatesAsync()
    {
        var jsonResponse = await _apiManager.GetCandidatesAsync();
        var candidates = JsonSerializer.Deserialize<List<Candidate>>(jsonResponse);

        foreach (var candidate in candidates)
        {
            if (!_context.Candidates.Any(c => c.Email == candidate.Email))
            {
                _context.Candidates.Add(candidate);
            }
        }

        await _context.SaveChangesAsync();
    }
}