using System.Collections;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;

namespace PanelApp.BL.LotteryManager;

public interface ILotteryManager
{
    public IEnumerable<(Dictionary<string,string> criteria, double percentage)> CrossCriteriaForLottery(
        Dictionary<string, List<(string value, double percentage)>> characteristicInput);

    public IEnumerable<(List<CitizenCharacteristic> characteristics, double percentage)> CrossCharacteristics(
        List<(CitizenCharacteristic characteristic, double percentage)> characteristicInput);
    
    //public IEnumerable<Candidate> DrawCandidatesFromCriteria(
       // List<(Dictionary<string, string> criteria, double percentage)> groups, int totalSelect);

    /*public IEnumerable<Candidate> DrawCandidatesFromIndependentCriteria(
        List<(Dictionary<string, string> criteria, double percentage)> groups, int totalSelect);*/

    public IEnumerable<Candidate> DrawCandidatesFromPanel(
        Panel panel);
}