using PanelApp.BL.Domain.citizenpanel;
using PanelApp.DAL.EF;

namespace PanelApp.DAL.postRepository;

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

    public IEnumerable<Post> ReadPostsByPanelPageId(long panelPageId)
    {
        return _context.Posts
            .Where(p => p.PanelPageId == panelPageId)
            .ToList();
    }

    public void UpdatePost(Post post)
    {
        _context.Posts.Update(post);
        _context.SaveChanges();
    }

    public Post ReadPostById(long postId)
    {
        return _context.Posts.Find(postId);
    }

    public void DeletePost(Post post)
    {
        _context.Posts.Remove(post);
        _context.SaveChanges();
    }
}