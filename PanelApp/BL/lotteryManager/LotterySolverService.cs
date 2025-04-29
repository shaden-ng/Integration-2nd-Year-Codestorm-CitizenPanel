using System;
using Google.OrTools.Sat;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.lotteryManager;

public class LotterySolverService
{
    public IEnumerable<Candidate>
        SolveLotteryWithIndependentCriteria(
            List<Candidate> candidates, //Give a list with all candidates that have the matching criteria using LotteryManager
            List<(Dictionary<string, string> criteria, double percentage)> criteriaPercentages,
            int totalToSelect)

    {
        var model = new CpModel(); //Declare model
        int totalCandidates = candidates.Count; //How many candidates?
        var x = new IntVar[totalCandidates]; //Create a list to mark which candidates we select.

        for (int i = 0; i < totalCandidates; i++) //Fill list wtih BoolVars for model.
        {
            x[i] = model.NewBoolVar($"x[{i}]");
        }
        
        //Constraint 1: The amount of x that are 'true' must be equal to totalToSelect
        //This way we also don't have to worry about people getting picked twice: You can't be 'true' twice so will still only count once.
        model.Add(LinearExpr.Sum(x) == totalToSelect);
        
        
        //Constraint 2: For each criteria we want at least percentage% of the total selected.
        foreach (var (criteriaDict, percentage) in criteriaPercentages)
        {
            foreach (var kvp in criteriaDict)
            {
                string key = kvp.Key.ToUpper();
                string value = kvp.Value.ToUpper();

                var relevantIndices = candidates //Select everyone with this criteria and grab the index.
                    .Select((c, i) => new { Candidate = c, Index = i })
                    .Where(c => c.Candidate.Characteristics
                        .Any(ch => ch.CharacteristicKey.ToUpper() == key
                                   && ch.CharacteristicValue == value))
                    .Select(c => c.Index)
                    .ToList();

                int expectedCount = (int)Math.Round(totalToSelect * percentage);

                var expr = LinearExpr.Sum(relevantIndices.Select(i => x[i]));
                model.Add(expr >= expectedCount);  //For each criteria, at least THIS amount
            }
        }
    }
}