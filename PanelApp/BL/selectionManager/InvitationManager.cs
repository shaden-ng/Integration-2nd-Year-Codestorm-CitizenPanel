namespace PanelApp.BL.selectionManager;
using Domain.selection;
using System;
using System.Collections.Generic;

using QRCoder;
using DAL.selectionRepository;

public class InvitationManager : IInvitationManager
    {
        private readonly IInvitationRepository _invitationRepository;

        public InvitationManager(IInvitationRepository invitationRepository)
        {
            _invitationRepository = invitationRepository;
        }

        public void AddInvitation(Invitation invitation)
        {
            if (invitation == null) throw new ArgumentNullException(nameof(invitation));

            string invitationUrl = "https://example.com/" + invitation.SecurityCode;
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

        public bool ValidateQrCode(string invitationCode)
        {
            var invitation = _invitationRepository.ReadInvitationsByQrCode(invitationCode);

            if (invitation == null) 
                throw new Exception("Invitation not found.");

            if (invitation.IsValid())
            {
                _invitationRepository.UpdateInvitation(invitation);
                return true;
            }

            return false;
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
    }