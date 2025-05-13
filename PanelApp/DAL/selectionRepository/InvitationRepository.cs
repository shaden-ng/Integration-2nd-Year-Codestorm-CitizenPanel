using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PanelApp.BL.Domain.user;
using PanelApp.BL.Domain.selection;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.SelectionRepository;

public class InvitationRepository : IInvitationRepository
{
    private readonly PanelAppDbContext _context;
    private readonly ILogger<InvitationRepository> _logger;
    
    public InvitationRepository(PanelAppDbContext context, ILogger<InvitationRepository> logger)
    {
        _context = context;
        _logger = logger;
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

    public Invitation ReadInvitationWithCandidateBySecurityCode(string securityCode)
    {
        _logger.LogInformation("Retrieving invitation with security code: {SecurityCode}", securityCode);
        return _context.Invitations
            .Include(i => i.Candidate)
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

    public Candidate ReadCandidateById(long candidateId)
    {
        return _context.Candidates.Find(candidateId);
    }
}