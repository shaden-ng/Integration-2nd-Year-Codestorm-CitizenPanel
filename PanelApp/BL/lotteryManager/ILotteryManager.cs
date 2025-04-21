using PanelApp.BL.Domain.selection;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.lotteryManager;

public interface ILotteryManager
{
    public ICollection<Candidate> DrawPeople(List<LotteryGroup> groups, int totalToSelect);

    public ICollection<Candidate> CreateDrawing(
        Dictionary<string, List<(string value, double percentage)>> criteriaInput, int totalSelect);

}