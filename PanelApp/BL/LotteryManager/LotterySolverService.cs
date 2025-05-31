using Google.OrTools.Sat;
using PanelApp.BL.Domain.User;

namespace PanelApp.BL.LotteryManager;

public class LotterySolverService
{
    public IEnumerable<Candidate>
        SolveLotteryWithIndependentCriteria(
            List<Candidate> candidates, 
            List<(Dictionary<string, string> criteria, double percentage)> criteriaPercentages,
            int totalToSelect)

    {
        var model = new CpModel(); 
        int totalCandidates = candidates.Count; 
        var x = new BoolVar[totalCandidates]; 
        for (int i = 0; i < totalCandidates; i++) 
        {
            x[i] = model.NewBoolVar($"x[{i}]");
        }

        model.Add(LinearExpr.Sum(x) == totalToSelect);
        
        foreach (var (criteriaDict, percentage) in criteriaPercentages)
        {
            var matchingCandidates = candidates.AsQueryable();
            foreach (var kvp in criteriaDict)  
            {
                string key = kvp.Key.ToUpper();
                string value = kvp.Value.ToUpper();
                matchingCandidates = matchingCandidates.Where(c =>
                    c.Characteristics.Any(c => c.CharacteristicKey == key && c.CharacteristicValue == value));
            }

            var relevantIndices = new List<int>();
            foreach (var candidate in matchingCandidates)
            {
                int index = candidates.IndexOf(candidate);
                relevantIndices.Add(index);
            }

            int expectedCount = (int)Math.Round(totalToSelect * percentage);

            var expr = LinearExpr.Sum(relevantIndices.Select(i => x[i]));
            model.Add(expr >= expectedCount); 
        }
        
        var solver = new CpSolver();
        var status = solver.Solve(model);

        if (status == CpSolverStatus.Optimal || status == CpSolverStatus.Feasible)
        {
            var selected = new List<Candidate>(); 
            for (int i = 0; i < totalCandidates; i++)
            {
                if (solver.BooleanValue(x[i]))
                    selected.Add(candidates[i]);
            }

            return selected;
        }
        Console.Out.WriteLine("WARNING: Solver failed to find solution.");
        return Enumerable.Empty<Candidate>();
    }
}