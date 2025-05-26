using Google.OrTools.Sat;
using PanelApp.BL.Domain.User;

namespace PanelApp.BL.LotteryManager;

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
        var x = new BoolVar[totalCandidates]; //Create a list to mark which candidates we select.

        for (int i = 0; i < totalCandidates; i++) //Fill list with BoolVars for model.
        {
            x[i] = model.NewBoolVar($"x[{i}]");
        }
        
        //Constraint 1: The amount of x that are 'true' must be equal to totalToSelect
        //This way we also don't have to worry about people getting picked twice: You can't be 'true' twice so will still only count once.
        model.Add(LinearExpr.Sum(x) == totalToSelect);
        
        
        //Constraint 2: For each criteria we want at least percentage% of the total selected.
        foreach (var (criteriaDict, percentage) in criteriaPercentages)
        {
            var matchingCandidates = candidates.AsQueryable();
            foreach (var kvp in criteriaDict)   //Create a list of every candidate with every criteria.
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
            model.Add(expr >= expectedCount);  //For each criteria, at least THIS amount
        }
        
        //Solver
        var solver = new CpSolver();
        var status = solver.Solve(model);

        if (status == CpSolverStatus.Optimal || status == CpSolverStatus.Feasible) //Once the solver finds an optimal solution, or barring that a POSSIBLE solution
        {
            var selected = new List<Candidate>(); //Make a list of candidates to return
            for (int i = 0; i < totalCandidates; i++)
            {
                if (solver.BooleanValue(x[i]))
                    selected.Add(candidates[i]);
            }

            return selected;
        }
        Console.Out.WriteLine("WARNING: Solver failed to find solution.");
        return Enumerable.Empty<Candidate>(); //If no solution is found, return empty list.
    }
}