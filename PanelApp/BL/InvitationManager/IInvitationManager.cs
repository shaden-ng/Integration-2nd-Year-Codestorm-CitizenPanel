using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;

namespace PanelApp.BL.InvitationManager;

public interface IInvitationManager
{
    public Invitation AddInvitation(long panelId, DateTime periodStartDate, DateTime periodEndDate, string knownCharacteristic);
    public List<ValidationResult> VerifyCode(string securityCode);
    public Invitation GetInvitation(long id);
    public IEnumerable<Invitation> GetAllInvitations();
    public void ChangeInvitation(Invitation invitation);
    public void RemoveInvitation(long id);
    // public byte[] GenerateQrCode(string url);
    public Invitation GetInvitationWithCandidateAndPanelBySecurityCode(string securityCode);
    public Invitation GetInvitationByCandidate(Candidate candidate);
    public bool CloseInvitation(Invitation invitation);
}