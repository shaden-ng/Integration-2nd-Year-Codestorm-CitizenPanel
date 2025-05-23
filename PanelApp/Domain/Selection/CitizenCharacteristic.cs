using PanelApp.BL.Domain.User;

namespace PanelApp.BL.Domain.Selection;

public class CitizenCharacteristic
{
    public long Id { get; set; }
    public string CharacteristicKey { get; set; }
    public string CharacteristicValue { get; set; }
    public ICollection<Candidate> Candidates;
}