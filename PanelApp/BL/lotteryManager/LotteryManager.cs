using Microsoft.AspNetCore.Identity;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;
using PanelApp.BL.panelManager;
using PanelApp.BL.userManager;

namespace PanelApp.BL.lotteryManager;

public class LotteryManager : ILotteryManager
{
    private readonly IPanelManager _panelManager;
    private readonly IUserManager _userManager;

    public LotteryManager(IPanelManager panelManager, IUserManager userManager)
    {
        _panelManager = panelManager;
        _userManager = userManager;
    }

    public ICollection<Candidate> DrawPeople(List<LotteryGroup> groups, int totalToSelect)
    {
        var result = new List<Candidate>();
        var random = new Random();

        foreach (var group in groups)
        {
            int drawCount = (int)Math.Round(totalToSelect * group.Percentage); //How many are needed?
            var matches = _userManager.GetAllCandidatesWithCriteria(group.Criteria); //Who qualifies?
            var selected = matches.OrderBy(x => random.Next()).Take(drawCount).ToList();
            result.AddRange(selected);
        }

        return result;
    }

    public ICollection<Candidate> CreateDrawing(Dictionary<string,List<(string value, double percentage)>> criteriaInput, int totalSelect)
    {
        //Step 1: Group values
        var groupedValues = criteriaInput.Select(kvp =>
            kvp.Value.Select(vp => new KeyValuePair<string, (string, double)>(kvp.Key, vp))
        ).ToList();

        // Cartesian product using aggregate
        var crossed = groupedValues.Aggregate(
            seed: new List<Dictionary<string, (string, double)>> { new() },
            func: (acc, current) =>
                acc.SelectMany(dict =>
                    current.Select(kvp =>
                    {
                        var newDict = new Dictionary<string, (string, double)>(dict);
                        newDict[kvp.Key] = kvp.Value;
                        return newDict;
                    })
                ).ToList()
        );

        // Step 2: Convert combinations into LotteryGroups
        var groups = crossed.Select(combo =>
        {
            var criteria = combo.ToDictionary(kvp => kvp.Key.ToUpper(), kvp => kvp.Value.Item1.ToUpper());
            double percentage = combo.Aggregate(1.0, (acc, kvp) => acc * kvp.Value.Item2);
            return new LotteryGroup
            {
                Criteria = criteria,
                Percentage = percentage
            };
        }).ToList();

        return DrawPeople(groups, totalSelect);
    }
}