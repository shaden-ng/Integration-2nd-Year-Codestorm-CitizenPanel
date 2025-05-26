using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.user;

namespace PanelApp.BL.Domain.selection;

public class CitizenCharacteristic
{
    public long Id { get; set; }
    [Required]
    public string CharacteristicKey { get; set; }
    public string CharacteristicValue { get; set; }
    public ICollection<Candidate> Candidates;

    //navigation property
    public Criteria Criteria { get; set; } 
}