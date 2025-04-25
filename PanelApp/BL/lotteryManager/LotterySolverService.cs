using System;
using Google.OrTools.Sat;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.lotteryManager;

public class LotterySolverService
{
    public IEnumerable<Candidate>
        SolveLotteryWithIndependentCriteria( 
            List<Candidate> candidates,//Give a list with all candidates that have the matching criteria using LotteryManager
            List<(Dictionary<string, string> criteria,double percentage)> criteriaPercentages)

    {

    }
}