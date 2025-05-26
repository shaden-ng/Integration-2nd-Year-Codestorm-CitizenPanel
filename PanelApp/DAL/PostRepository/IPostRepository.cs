using PanelApp.BL.Domain.CitizenPanel;

namespace PanelApp.DAL.PostRepository;

public interface IPostRepository
{
    public Post CreatePost(Post post);
    public IEnumerable<Post> ReadPostsByPanelPage(long id);
    public void UpdatePost(Post post);
    public Post ReadPost(long id);
    public void DeletePost(Post post);
    public ProgressPost CreateProgressPost(ProgressPost post);
    public IEnumerable<ProgressPost> ReadProgressPostsByPanelPage(long panelPageId);
    public ProgressPost ReadProgressPost(long id);
    public void UpdateProgressPost(ProgressPost post);
    public void DeleteProgressPost(ProgressPost post);
}