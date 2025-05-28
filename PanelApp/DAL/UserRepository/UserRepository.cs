using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.User;
using PanelApp.DAL.EF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using PanelApp.BL.Domain.CitizenPanel;

namespace PanelApp.DAL.UserRepository;

public class UserRepository : IUserRepository
{
    private readonly PanelAppDbContext _context;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserRepository(PanelAppDbContext context, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _httpContextAccessor = httpContextAccessor;
    }
    
    public Candidate ReadCandidate(long id)
    {
        return _context.Candidates
            .Include(c => c.Name)
            .Single(c => c.Id == id);
    }

    public Candidate ReadCandidateWithCharacteristics(long id)
    {
        return _context.Candidates
            .Include(c => c.Name)
            .Include(c => c.Characteristics)
            .Single(c => c.Id == id);
    }

    public Candidate CreateCandidate(Candidate candidate)
    {
        _context.Candidates.Add(candidate);
        _context.SaveChanges();
        return candidate;
    }

    public IEnumerable<Candidate> ReadAllCandidates()
    {
        return _context.Candidates.ToList();
    }

    public IEnumerable<Candidate> ReadAllCandidatesWithNameAndCharacteristics()
    {
        return _context.Candidates.Include(c => c.Name).Include(c=> c.Characteristics);
    }

    public void UpdateCandidate(Candidate candidate)
    {
        _context.Candidates.Update(candidate);
        _context.SaveChanges();
    }

    public PanelMember ReadPanelMember(long id)
    {
        return _context.PanelMembers.Find(id);
    }

    public IEnumerable<Candidate> ReadCandidatesByCharacteristics(Dictionary<string,string> characteristics)
    {
        var query = _context.Candidates.Include(c => c.Characteristics).AsQueryable();

        foreach (var kvp in characteristics)
        {
            string key = kvp.Key.ToUpper();
            string value = kvp.Value.ToUpper();

            query = query.Where(c =>
                c.Characteristics.Any(c => c.CharacteristicKey == key && c.CharacteristicValue == value));
        }

        return query.ToList();
    }
    
    public PanelMember ReadPanelMemberByUsername(string username)
    {
        return _context.PanelMembers.SingleOrDefault(pm => pm.Username == username);
    }

    public Admin ReadCurrentAdmin(string userId)
    {
        // If userId is null, extract it from the current HttpContext
        if (string.IsNullOrEmpty(userId))
        {
            userId = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        }
        
        if (string.IsNullOrEmpty(userId) || !long.TryParse(userId, out long adminId))
        {
            return null;
        }
        
        return _context.Users
            .OfType<Admin>()
            .Include(a => a.Name)
            .SingleOrDefault(a => a.Id == adminId);
    }

    public void CreatePanelMember(PanelMember panelMember)
    {
        _context.PanelMembers.Add(panelMember);
        _context.SaveChanges();
    }


    public AdminPlatform ReadAdminPlatform(long adminPlatformId)
    {
        return _context.AdminPlatform
            .Include(ap => ap.Admins)
            .Include(ap => ap.Organizations)
            .SingleOrDefault(ap => ap.Id == adminPlatformId);
    }
    
    public PanelMember ReadPanelMemberByEmail(string email)
    {
        return _context.PanelMembers.Single(p => p.Email == email);
    }
}