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
    public Invitation ReadInvitationWithPeriodById(long id)
    {
        return _context.Invitations.Include(i => i.Period).Single(i => i.Id == id);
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
        var invitation = _context.Invitations.SingleOrDefault(i => i.Id == id);
        if (invitation != null)
        {
            _context.Invitations.Remove(invitation);
            _context.SaveChanges();
        }
    }

    public Invitation ReadInvitationWithCandidateBySecurityCode(string securityCode)
    {
        // return _context.Invitations.FirstOrDefault(i => i.SecurityCode == securityCode);
        return _context.Invitations.Include(i=> i.Candidate).SingleOrDefault(i => i.SecurityCode == securityCode);
    }

    public Invitation ReadInvitationsByQrCode(string qrCode)
    {
        return _context.Invitations.FirstOrDefault(i => i.SecurityCode == qrCode);
    }

    public Invitation ReadInvitationByCandidate(Candidate candidate)
    {
        // return _context.Invitations.FirstOrDefault(i => i.Candidate == candidate);
        return _context.Invitations.SingleOrDefault(i => i.Candidate == candidate);
    }

    public Candidate ReadCandidateById(long candidateId)
    {
        return _context.Candidates.Find(candidateId);
    }
}