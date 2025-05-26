// ProgressPostViewModel.cs
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using PanelApp.BL.Domain.Meeting;

namespace PanelApp.UI.Web.Models
{
    public class ProgressPostViewModel
    {
        public long Id { get; set; }
        [Required(ErrorMessage = "Titel is verplicht")]
        public string Title { get; set; }
        
        [Required(ErrorMessage = "Inhoud is verplicht")]
        public string Content { get; set; }
        
        [Display(Name = "Aanbeveling")]
        public long? SelectedRecommendationId { get; set; }
        
        public List<SelectListItem> Recommendations { get; set; }
        
        [Display(Name = "Toon resultaten")]
        public bool ShowChart { get; set; }
        
        public long PanelPageId { get; set; }
    }
}