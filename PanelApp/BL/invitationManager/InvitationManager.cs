using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.BL.lotteryManager;
using PanelApp.BL.panelManager;
using PanelApp.BL.userManager;

namespace PanelApp.BL.InvitationManager;
using Domain.selection;
using System;
using System.Collections.Generic;

using QRCoder;
using DAL.selectionRepository;

public class InvitationManager : IInvitationManager
    {
        private readonly IInvitationRepository _invitationRepository;
        private readonly IPanelManager _panelManager;
        private readonly ILotteryManager _lotteryManager;
        public InvitationManager(IInvitationRepository invitationRepository, ILotteryManager lotteryManager, IPanelManager panelManager)
        {
            _invitationRepository = invitationRepository;
            _panelManager = panelManager;
            _lotteryManager = lotteryManager;
        }

        public Invitation AddInvitation(long panelMembersAmount, long panelId, DateTime periodStartDate, DateTime periodEndDate, string status/*, Dictionary<string, string> criterias*/)
        {
            // IEnumerable<Candidate> candidates = _lotteryManager.DrawCandidatesFromCriteria();//todo dictionary
            Candidate candidate = new Candidate(); //TODO vewijderen
            
            Panel panel = _panelManager.GetPanelWithPanelPage(panelId);
            Period period = new Period { StartDate = periodStartDate, EndDate = periodEndDate };
            Invitation invitation = new Invitation { Candidate = candidate, Panel = panel , Period = period, Status = Enum.Parse<Status>(status.ToUpper()) }; // TODO kan zijn enum parse fout (casting string to enum) or maybe dates
            
            // string invitationUrl = "https://localhost:5097/Participate/SecurityCheck" + invitation.SecurityCode;
            string invitationUrl = "https://localhost:5097/Participate/SecurityCheck";
            // string invitationUrl = "https://codestorm.be/Participate/SecurityCheck"; //TODO vevang voor deployment
            invitation.QrCode = GenerateQrCode(invitationUrl);
            invitation.Url = invitationUrl;
            
            _invitationRepository.CreateInvitation(invitation);
            return invitation;
        }

        private Candidate GetCandidateById(long candidateId)
        {
            return _invitationRepository.ReadCandidateById(candidateId);
        }

        public byte[] GenerateQrCode(string url)
        {
            using var qrGenerator = new QRCodeGenerator();
            using var qrCodeData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
            using var qrCode = new PngByteQRCode(qrCodeData);
            return qrCode.GetGraphic(10);  // 10px per module
        }

        public Invitation GetInvitationWithCandidateBySecurityCode(string securityCode)
        {
            return _invitationRepository.ReadInvitationWithCandidateBySecurityCode(securityCode);
        }

        public bool VerifyCode(string securityCode)
        {
            var invitation = _invitationRepository.ReadInvitationWithCandidateBySecurityCode(securityCode);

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