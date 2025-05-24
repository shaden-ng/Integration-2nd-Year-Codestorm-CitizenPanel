using PanelApp.BL.Domain.Suggestion;
using System.Collections.Generic;

namespace PanelApp.UI.Web.Models
{
    public class QuizResultViewModel
    {
        public IEnumerable<AnswerOption> Answers { get; set; }

        public int TotalScore { get; set; }
        public AmbitionLevel SuggestedAmbitionLevel { get; set; } // The system-suggested ambition level
        public IEnumerable<AmbitionLevel> AllAmbitionLevels { get; set; } // All available ambition levels for browsing
        public AmbitionLevel UserSelectedAmbitionLevel { get; set; } // If user explicitly selects a different one to view
    }
}