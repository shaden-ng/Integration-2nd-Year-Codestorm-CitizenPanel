using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Util;
using PanelApp.BL.PanelManager;
using QRCoder;
using PanelApp.BL.Domain.Selection;
using PanelApp.BL.Domain.User;
using PanelApp.BL.LotteryManager;
using PanelApp.DAL.SelectionRepository;
using QRCoder;

namespace PanelApp.BL.InvitationManager;

public class InvitationManager : IInvitationManager
{
    private readonly IInvitationRepository _invitationRepository;
    private readonly IPanelManager _panelManager;
    private readonly ILotteryManager _lotteryManager;

    public InvitationManager(IInvitationRepository invitationRepository, ILotteryManager lotteryManager,
        IPanelManager panelManager)
    {
        _invitationRepository = invitationRepository;
        _panelManager = panelManager;
        _lotteryManager = lotteryManager;
    }

    public Invitation AddInvitation(long panelId, DateTime periodStartDate, DateTime periodEndDate, string knownCharacteristic)
    {
        Panel panel =
            _panelManager.GetPanelWithPanelCriteriaAndCriteriaAndCitizenCharacteristicsAndAnswerOptions(panelId);
        Candidate candidate = new Candidate();
        foreach (var criteria in panel.PanelCriteria.Criterias)
        {
            foreach (var cc in criteria.CitizenCharacteristic)
            {
                if (criteria.AskCandidate == true)
                {
                    if (cc.CharacteristicValue == knownCharacteristic)
                    {
                        candidate.Characteristics.Add(cc);
                    }
                }
            }
        }

        Period period = new Period { StartDate = periodStartDate, EndDate = periodEndDate };
        Invitation invitation = new Invitation
        {
            Candidate = candidate, Panel = panel, Period = period, Status = Status.ACTIVE
        };

        // string invitationUrl = "https://localhost:5097/Participate/SecurityCheck" + invitation.SecurityCode;
        string invitationUrl = "https://localhost:5097/Participate/SecurityCheck"; //TODO vevang voor deployment
        string qrCodeUrl = $"https://codestorm.be/Participate/SecurityCheck/{invitation.SecurityCode}";
        
        invitation.QrCode = GenerateQrCode(qrCodeUrl);
        invitation.Url = invitationUrl;
        invitation.Candidate = candidate;
        
        _invitationRepository.CreateInvitation(invitation);
        return invitation;
    }

    private Candidate GetCandidate(long candidateId)
    {
        return _invitationRepository.ReadCandidate(candidateId);
    }

    public byte[] GenerateQrCode(string url)
    {
        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new PngByteQRCode(qrCodeData);
        return qrCode.GetGraphic(10); // 10px per module
    }

    public Invitation GetInvitationWithCandidateAndPanelBySecurityCode(string securityCode)
    {
        return _invitationRepository.ReadInvitationWithCandidateAndPanelBySecurityCode(securityCode);
    }

    public bool VerifyCode(string securityCode)
    {
        var invitation = _invitationRepository.ReadInvitationWithCandidateAndPanelBySecurityCode(securityCode);

        if (invitation == null)
        {
            return false;
        }

        // Controleer of de uitnodiging al is gebruikt
        if (invitation.Status == Status.USED)
        {
            return false;
        }

        // Controleer de geldigheidsperiode
        var now = DateTime.UtcNow; // Gebruik UTC voor consistentie
        if (now < invitation.Period.StartDate)
        {
            return false;
        }

        if (now > invitation.Period.EndDate)
        {
            return false;
        }

        if (!invitation.IsValid()) return false;
        _invitationRepository.UpdateInvitation(invitation);
        return true;
    }

    public Invitation GetInvitation(long id)
    {
        return _invitationRepository.ReadInvitationWithPeriod(id);
    }

    public IEnumerable<Invitation> GetAllInvitations()
    {
        return _invitationRepository.ReadAllInvitations();
    }

    public void ChangeInvitation(Invitation invitation)
    {
        if (invitation == null) throw new ArgumentNullException(nameof(invitation));

        if (!invitation.IsValid()) throw new InvalidOperationException("Invitation is not valid.");

        _invitationRepository.UpdateInvitation(invitation);
    }

    public void RemoveInvitation(long id)
    {
        var invitation = _invitationRepository.ReadInvitationWithPeriod(id);
        if (invitation == null) throw new KeyNotFoundException("Invitation not found.");

        _invitationRepository.DeleteInvitation(id);
    }

    public Invitation GetInvitationByCandidate(Candidate candidate)
    {
        return _invitationRepository.ReadInvitationByCandidate(candidate);
    }

    public bool CloseInvitation(Invitation invitation) //return a bool (the status) to confirm it's closed
    {
        if (invitation == null) throw new ArgumentNullException(nameof(invitation));

        if (!invitation.IsValid()) throw new InvalidOperationException("Invitation is not valid.");

        invitation.Status = Status.USED;

        _invitationRepository.UpdateInvitation(invitation);

        if (_invitationRepository.ReadInvitationWithPeriod(invitation.Id).Status == Status.USED)
        {
            return true;
        }
        else return false;
    }
}