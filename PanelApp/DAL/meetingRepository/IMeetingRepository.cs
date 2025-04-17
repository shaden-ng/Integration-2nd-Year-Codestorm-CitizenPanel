using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.meeting;

namespace PanelApp.DAL.meetingRepository;

public interface IMeetingRepository
{
    PanelPage CreatePanelPage(PanelPage panelPage);
    Recommendation CreateRecommendation(Recommendation recommendation);
    PanelPage ReadPanelPageWithRecommendationById(long id);
    PanelPage ReadPanelPageById(long panelPageId);
}