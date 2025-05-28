using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.UserManager;

namespace PanelApp.BL.LotteryManager;

public class LotteryManager : ILotteryManager
{
    private readonly IUserManager _userManager;
    private readonly LotterySolverService _lotterySolverService;

    public LotteryManager(IUserManager userManager, LotterySolverService lotterySolverService)
    {
        _userManager = userManager;
        _lotterySolverService = lotterySolverService;
    }

    public IEnumerable<(Dictionary<string,string> criteria, double percentage)> CrossCriteriaForLottery(
        Dictionary<string,List<(string value,double percentage)>> characteristicInput) //Pass through to lottery drawing
    {
        //CROSSING CRITERIA
        //Grouping characteristics together
        var groupedValues = characteristicInput.Select(kvp =>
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
        
        //Seperating data into groups
        foreach (var combo in crossed)
        {
            var criteria = combo.ToDictionary(kvp => kvp.Key.ToUpper(), kvp => kvp.Value.Item1.ToUpper());
            double percentage = combo.Aggregate(1.0, (acc, kvp) => acc * kvp.Value.Item2);
            yield return (criteria, percentage);
        };
    }
    public IEnumerable<(List<CitizenCharacteristic> characteristics, double percentage)> CrossCharacteristics(
        List<(CitizenCharacteristic characteristic, double percentage)> characteristicInput) //Pass through to lottery drawing
    {
        //CROSSING CRITERIA
        //Grouping characteristics together by key
        var groupedValues = characteristicInput.GroupBy(c => c.characteristic.CharacteristicKey)
            .Select(g => g.Select(x =>
                new KeyValuePair<string, (string value, double percentage)>(
                    g.Key,
                    (x.characteristic.CharacteristicValue, x.percentage)
                    )
            )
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
        
        //Seperating data into groups
        foreach (var combo in crossed)
        {
            var characteristics = combo.Select(kvp => new CitizenCharacteristic
            {
                CharacteristicKey = kvp.Key,
                CharacteristicValue = kvp.Value.Item1
            }).ToList();
            double percentage = combo.Aggregate(1.0, (acc, kvp) => acc * kvp.Value.Item2/100)*100;
            yield return(characteristics,percentage);
        };
    }

    /*public IEnumerable<Candidate> DrawCandidatesFromIndependentCriteria(
        List<(Dictionary<string, string> criteria, double percentage)> groups, int totalSelect)
    {

        var newGroups = new List<(Dictionary<string,string>,double)>();
        
        var allCandidates = _userManager.GetAllCandidates();
        var matchingCandidates = new HashSet<Candidate>(); //HashSet avoids duplicates 
        foreach (var group in groups) //Create the list of candidates with the criteria.
        {
            var candidates = _userManager.GetCandidatesByCharacteristics(group.criteria);
            foreach (var candidate in candidates)
            {
                matchingCandidates.Add(candidate);
            }
        }
        //return matchingCandidates;
        return _lotterySolverService.SolveLotteryWithIndependentCriteria(allCandidates.ToList(), groups, totalSelect);
    }*/
    
    public IEnumerable<Candidate> DrawCandidatesFromPanel(Panel panel)
    {
        var groups = new List<(Dictionary<string,string>,double)>();
        var criteria = panel.PanelCriteria;
        var totalToSelect = panel.Size;
        foreach (var criterium in criteria.Criterias)
        {
            foreach (var characteristic in criterium.CitizenCharacteristic)
            {
                var dict = new Dictionary<string,string>{[characteristic.CharacteristicKey] = characteristic.CharacteristicValue};
                var percent = criterium.Percentage/100;
                var characteristics = criterium.CitizenCharacteristic;
                groups.Add((dict,percent));

            }
        }
        return _lotterySolverService.SolveLotteryWithIndependentCriteria(panel.ReserveesList.ToList(),groups,totalToSelect);
    }
}