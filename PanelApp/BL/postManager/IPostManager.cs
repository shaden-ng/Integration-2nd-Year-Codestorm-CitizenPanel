using PanelApp.BL.Domain.citizenPanel;

namespace PanelApp.BL.PostManager;

public interface IPostManager
{
    public Post GetPost(long postId);
    public void RemovePost(Post post);
    public Post AddPost(long id, string title, string content, bool isPublic);
    public IEnumerable<Post> GetPostsByPanelPage(long panelPageId);
    public Post UpdatePost(long id, string title, string content, bool isPublic);
}