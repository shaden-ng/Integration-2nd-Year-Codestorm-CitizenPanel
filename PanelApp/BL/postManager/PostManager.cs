using PanelApp.BL.Domain.citizenpanel;
using PanelApp.DAL.postRepository;

namespace PanelApp.BL.postManager;

public class PostManager : IPostManager
{
    private readonly IPostRepository _postRepository;

    public PostManager(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public Post GetPostById(long postId)
    {
        return _postRepository.ReadPostById(postId);
    }

    public void RemovePost(Post post)
    {
        _postRepository.DeletePost(post);
    }

    public Post AddPost(Post post)
    {
        return _postRepository.CreatePost(post);
    }

    public IEnumerable<Post> GetPostsByPanelPageId(long panelPageId)
    {
        return _postRepository.ReadPostsByPanelPageId(panelPageId);
    }

    public void UpdatePost(Post post)
    {
        _postRepository.UpdatePost(post);
    }
}