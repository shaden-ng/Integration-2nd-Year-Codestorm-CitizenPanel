using System.Collections.Generic;
using PanelApp.BL.Domain.util; // Added for AmbitionLevelType

namespace PanelApp.BL.Domain.suggestion
{
    public class ProcessPhase
    {
        public long Id { get; set; }
        public string Name { get; set; } // e.g., "Rekruteren van deelnemers"
        public string AmbitionLevelDescription { get; set; } // e.g., "Ambitieus en duur = een “state of the art” loting"
        public List<string> SupportingFeatures { get; set; } = new List<string>(); // e.g., "Link naar loting module"
        public int Order { get; set; } // To maintain the order of phases

        public long SuggestionId { get; set; }
        public Suggestion Suggestion { get; set; }

        public ProcessPhase()
        {
        }

        public ProcessPhase(string name, string ambitionLevelDescription, int order)
        {
            Name = name;
            AmbitionLevelDescription = ambitionLevelDescription;
            Order = order;
        }
    }
}
