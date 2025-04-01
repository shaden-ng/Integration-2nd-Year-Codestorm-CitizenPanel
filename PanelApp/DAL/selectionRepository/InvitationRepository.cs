using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.selectionRepository;
using BL.Domain.selection;
using EF;

public class InvitationRepository : IInvitationRepository
{
    private readonly PanelAppDbContext _context;

    public InvitationRepository(PanelAppDbContext context)
    {
        _context = context;
    }
    public void CreateInvitation(Invitation invitation)
    {
        _context.Invitations.Add(invitation);
        _context.SaveChanges();
    }
    public Invitation ReadInvitationById(long id)
    {
        return _context.Invitations.FirstOrDefault(i => i.Id == id);
    }
    public IEnumerable<Invitation> ReadAllInvitations()
    {
        return _context.Invitations.ToList();
    }
    public void UpdateInvitation(Invitation invitation)
    {
        _context.Invitations.Update(invitation);
        _context.SaveChanges();
    }
    public void DeleteInvitation(long id)
    {
        var invitation = _context.Invitations.FirstOrDefault(i => i.Id == id);
        if (invitation != null)
        {
            _context.Invitations.Remove(invitation);
            _context.SaveChanges();
        }
    }

    public Invitation ReadInvitationBySecurityCode(string securityCode)
    {
        return _context.Invitations
            .Include(i => i.Candidate)
            .FirstOrDefault(i => i.SecurityCode == securityCode);
    }

    public Invitation ReadInvitationsByQrCode(string qrCode)
    {
        return _context.Invitations.FirstOrDefault(i => i.SecurityCode == qrCode);
    }

    public Invitation ReadInvitationByCandidate(Candidate candidate)
    {
        return _context.Invitations.FirstOrDefault(i => i.Candidate == candidate);
    }

    public Invitation ReadInvitationWithCandidate(long id)
    {
        return _context.Invitations.Include(i => i.Candidate).FirstOrDefault(i => i.Id == id);
    }

    public Invitation ReadInvitationBySecurityCodeWithCandidate(string securityCode)
    {
        return null;
    }



}