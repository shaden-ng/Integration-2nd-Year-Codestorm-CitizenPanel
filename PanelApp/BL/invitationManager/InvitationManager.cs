using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.citizenpanel;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;
using PanelApp.BL.panelManager;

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
        private readonly ILogger<InvitationManager> _logger;
        
        public InvitationManager(IInvitationRepository invitationRepository, ILogger<InvitationManager> logger, IPanelManager panelManager)
        {
            _invitationRepository = invitationRepository;
            _logger = logger;
            _panelManager = panelManager;
        }

        public Invitation AddInvitation(long candidateId, long panelId, DateTime periodStartDate, DateTime periodEndDate, string status )
        {
            Candidate candidate =  GetCandidateById(candidateId);
            Panel panel = _panelManager.GetPanelById(panelId);
            Period period = new Period { StartDate = periodStartDate, EndDate = periodEndDate };
            Invitation invitation = new Invitation { Candidate = candidate, Panel = panel , Period = period, Status = Enum.Parse<Status>(status.ToUpper()) }; // TODO kan zijn enum parse fout (casting string to enum) or maybe dates
            
            // if (invitation == null) throw new ArgumentNullException(nameof(invitation));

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

        public bool VerifyCode(string securityCode)
        {
            _logger.LogInformation($"Checking security code: {securityCode}");
            var invitation = _invitationRepository.ReadInvitationWithCandidateBySecurityCode(securityCode);

                if (invitation == null)
                {
                    _logger.LogWarning($"No invitation found for security code: {securityCode}");
                    return false;
                }
                
                // Controleer of de uitnodiging al is gebruikt
                if (invitation.Status == Status.USED)
                {
                    _logger.LogWarning($"Invitation {invitation.Id} has already been used");
                    return false;
                }
                
                // Controleer de geldigheidsperiode
                var now = DateTime.UtcNow; // Gebruik UTC voor consistentie
                if (now < invitation.Period.StartDate)
                {
                    _logger.LogWarning($"Invitation {invitation.Id} is not yet valid (starts at {invitation.Period.StartDate})");
                    return false;
                }

                if (now > invitation.Period.EndDate)
                {
                    _logger.LogWarning($"Invitation {invitation.Id} has expired (ended at {invitation.Period.EndDate})");
                    return false;
                }
                
                if (!invitation.IsValid()) return false;
                _invitationRepository.UpdateInvitation(invitation);
                return true;

                
                // Alles is in orde - uitnodiging is geldig
                _logger.LogInformation($"Valid invitation found: {invitation.Id}");
                return true;
            }
            // catch (Exception e)
            // {
            //     _logger.LogError(e, $"Error verifying security code: {securityCode}");
            //     return false;
            // }
        // }

        public Invitation GetInvitationById(long id)
        {
            return _invitationRepository.ReadInvitationWithPeriodById(id);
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
            var invitation = _invitationRepository.ReadInvitationWithPeriodById(id);
            if (invitation == null) throw new KeyNotFoundException("Invitation not found.");

            _invitationRepository.DeleteInvitation(id);
        }
        
        public Invitation GetInvitationBySecurityCode(string securityCode)
        {
            return _invitationRepository.ReadInvitationWithCandidateBySecurityCode(securityCode);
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

            if (_invitationRepository.ReadInvitationWithPeriodById(invitation.Id).Status == Status.USED)
            {
                return true;
            }
            else return false;
        }
        
        
    }