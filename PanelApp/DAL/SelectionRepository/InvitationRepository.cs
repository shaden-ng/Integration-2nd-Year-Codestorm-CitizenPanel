using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.User;
using PanelApp.BL.Domain.Selection;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.SelectionRepository;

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
    
    public Invitation ReadInvitationWithPeriod(long id)
    {
        return _context.Invitations
            .Include(i => i.Period)
            .Single(i => i.Id == id);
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

    public Invitation ReadInvitationWithCandidateAndPanelBySecurityCode(string securityCode)
    {
        return _context.Invitations
            .Include(i=> i.Candidate)
            .Include(inv => inv.Panel)
            .SingleOrDefault(i => i.SecurityCode == securityCode);
    }

    public Invitation ReadInvitationsByQrCode(string qrCode)
    {
        return _context.Invitations.FirstOrDefault(i => i.SecurityCode == qrCode);
    }

    public Invitation ReadInvitationByCandidate(Candidate candidate)
    {
        return _context.Invitations
            .SingleOrDefault(i => i.Candidate == candidate);
    }

    public Candidate ReadCandidate(long candidateId)
    {
        return _context.Candidates.Find(candidateId);
    }
}