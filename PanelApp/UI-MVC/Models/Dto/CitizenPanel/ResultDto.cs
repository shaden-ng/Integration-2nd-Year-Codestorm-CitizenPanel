using PanelApp.UI.Web.Models.Dto.Suggestion;
using PanelApp.UI.Web.Models.Dto.Suggestion.AnswerOption;

namespace PanelApp.UI.Web.Models.Dto.CitizenPanel;

public class ResultDto
{
    public SuggestionDto Suggestion { get; set; }
    public List<AnswerDto> Answers { get; set; }
}