using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.BL.postManager;

public interface IPostManager
{
    Post GetPostById(long postId);
    void RemovePost(Post post);
    Post AddPost(Post post);
    IEnumerable<Post> GetPostsByPanelPageId(long panelPageId);
    void UpdatePost(Post post);
    
}