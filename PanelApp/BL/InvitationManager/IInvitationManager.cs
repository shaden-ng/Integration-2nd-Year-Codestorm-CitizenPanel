using System.ComponentModel.DataAnnotations;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;

namespace PanelApp.BL.InvitationManager;

public interface IInvitationManager
{
    public Invitation AddInvitation(long panelId, DateTime periodStartDate, DateTime periodEndDate, string knownCharacteristic);
    public List<ValidationResult> VerifyCode(string securityCode);
    public Invitation GetInvitationWithCandidateAndPanelBySecurityCode(string securityCode);
    public bool CloseInvitation(Invitation invitation);
}