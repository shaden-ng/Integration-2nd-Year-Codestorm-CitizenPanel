using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.PostRepository;

public class PostRepository : IPostRepository
{
    
    private readonly PanelAppDbContext _context;

    public PostRepository(PanelAppDbContext context)
    {
        _context = context;
    }

    public Post CreatePost(Post post)
    {
        _context.Posts.Add(post);
        _context.SaveChanges();
        return post;
    }

    public IEnumerable<Post> ReadPostsByPanelPage(long id)
    {
        return _context.Posts
            .Where(p => p.Id == id)
            .ToList();
    }

    public void UpdatePost(Post post)
    {
        _context.Posts.Update(post);
        _context.SaveChanges();
    }

    public Post ReadPost(long id)
    {
        return _context.Posts
            .Include(p => p.PanelPage)
            .ThenInclude(pp => pp.Panel)
            .Single(p => p.Id == id);
    }

    public void DeletePost(Post post)
    {
        _context.Posts.Remove(post);
        _context.SaveChanges();
    }
    
    public ProgressPost CreateProgressPost(ProgressPost post)
    {
        _context.ProgressPosts.Add(post);
        _context.SaveChanges();
        return post;
    }
    
    public IEnumerable<ProgressPost> ReadProgressPostsByPanelPage(long panelPageId)
    {
        return _context.ProgressPosts
            .Where(p => p.PanelPageId == panelPageId).ToList();
    }
    
    public ProgressPost ReadProgressPost(long id)
    {
        return _context.ProgressPosts
            .Include(p => p.PanelPage)
            .ThenInclude(pp => pp.Panel)
            .Single(p => p.Id == id);
    }
    
    public void UpdateProgressPost(ProgressPost post)
    {
        _context.ProgressPosts.Update(post);
        _context.SaveChanges();
    }
    
    public void DeleteProgressPost(ProgressPost post)
    {
        _context.ProgressPosts.Remove(post);
        _context.SaveChanges();
    }
}