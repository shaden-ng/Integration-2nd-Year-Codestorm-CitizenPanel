using PanelApp.BL.Domain.citizenpanel;

namespace PanelApp.DAL.postRepository;

public interface IPostRepository
{
    Post CreatePost(Post post);
    IEnumerable<Post>ReadPostsByPanelPageId(long panelPageId);
    void UpdatePost(Post post);
    Post ReadPostById(long postId);
    void DeletePost(Post post);
}