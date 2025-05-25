using PanelApp.BL.Domain.CitizenPanel;

namespace PanelApp.DAL.SurveyRepository;

public interface ISurveyRepository
{
    void Create(Survey survey);
    Survey GetById(long id);
    IEnumerable<Survey> GetByPanelId(long panelId);
    IEnumerable<Survey> GetByOrganizationId(long organizationId);
    void Update(Survey survey);
    void Delete(long id);
}
