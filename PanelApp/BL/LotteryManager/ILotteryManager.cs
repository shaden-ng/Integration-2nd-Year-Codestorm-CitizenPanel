using System.Collections;
using PanelApp.BL.Domain.citizenPanel;
using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.LotteryManager;

public interface ILotteryManager
{
    public IEnumerable<Lottery> GetAllLotteries();
    public IEnumerable<(Dictionary<string,string> criteria, double percentage)> CrossCriteriaForLottery(
        Dictionary<string, List<(string value, double percentage)>> characteristicInput);
    //public IEnumerable<Candidate> DrawCandidatesFromCriteria(
       // List<(Dictionary<string, string> criteria, double percentage)> groups, int totalSelect);

    public IEnumerable<Candidate> DrawCandidatesFromIndependentCriteria(
        List<(Dictionary<string, string> criteria, double percentage)> groups, int totalSelect);

    public IEnumerable<Candidate> DrawCandidatesFromPanel(
        Panel panel);
}