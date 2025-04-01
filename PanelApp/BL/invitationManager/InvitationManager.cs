using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.util;

namespace PanelApp.BL.InvitationManager;
using Domain.selection;
using System;
using System.Collections.Generic;

using QRCoder;
using DAL.selectionRepository;

public class InvitationManager : IInvitationManager
    {
        private readonly IInvitationRepository _invitationRepository;
        private readonly ILogger<InvitationManager> _logger;
        
        public InvitationManager(IInvitationRepository invitationRepository, ILogger<InvitationManager> logger)
        {
            _invitationRepository = invitationRepository;
            _logger = logger;
        }

        public void AddInvitation(Invitation invitation)
        {
            if (invitation == null) throw new ArgumentNullException(nameof(invitation));

            // string invitationUrl = "https://localhost:5097/Participate/SecurityCheck" + invitation.SecurityCode;
            string invitationUrl = "https://codestorm.be/Participate/SecurityCheck";

            invitation.QrCode = GenerateQrCode(invitationUrl);

            _invitationRepository.CreateInvitation(invitation);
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
            var invitation = _invitationRepository.ReadInvitationBySecurityCode(securityCode);

            if (invitation == null) return false;

            if (!invitation.IsValid()) return false;
            _invitationRepository.UpdateInvitation(invitation);
            return true;
        }

        public Invitation GetInvitationById(int id)
        {
            return _invitationRepository.ReadInvitationById(id);
        }

        public IEnumerable<Invitation> GetAllInvitations()
        {
            return _invitationRepository.ReadAllInvitations();
        }

        public void UpdateInvitation(Invitation invitation)
        {
            if (invitation == null) throw new ArgumentNullException(nameof(invitation));

            if (!invitation.IsValid()) throw new InvalidOperationException("Invitation is not valid.");

            _invitationRepository.UpdateInvitation(invitation);
        }

        public void DeleteInvitation(int id)
        {
            var invitation = _invitationRepository.ReadInvitationById(id);
            if (invitation == null) throw new KeyNotFoundException("Invitation not found.");

            _invitationRepository.DeleteInvitation(id);
        }
        
        public Invitation GetInvitationBySecurityCode(string securityCode)
        {
            return _invitationRepository.ReadInvitationBySecurityCode(securityCode);
        }
        public Invitation GetInvitationBySecurityCodeWithCandidate(string securityCode)
        {
            return _invitationRepository.ReadInvitationBySecurityCodeWithCandidate(securityCode);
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

            if (_invitationRepository.ReadInvitationById(invitation.Id).Status == Status.USED)
            {
                return true;
            }
            else return false;
        }

        public Invitation GetInvitationWithCandidate(long id)
        {
            return _invitationRepository.ReadInvitationWithCandidate(id);
        }


    }