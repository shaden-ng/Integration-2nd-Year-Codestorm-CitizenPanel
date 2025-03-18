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
    public Invitation ReadInvitationById(int id)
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
    public void DeleteInvitation(int id)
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
        return _context.Invitations.FirstOrDefault(i => i.SecurityCode == securityCode);
    }

    public Invitation ReadInvitationsByQrCode(string qrCode)
    {
        return _context.Invitations.FirstOrDefault(i => i.SecurityCode == qrCode);
    }
}