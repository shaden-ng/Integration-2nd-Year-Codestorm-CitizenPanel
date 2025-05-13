using Microsoft.EntityFrameworkCore;
using PanelApp.BL.Domain.citizenPanel;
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
}