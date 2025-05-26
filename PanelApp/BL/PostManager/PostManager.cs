using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.DAL.PostRepository;

namespace PanelApp.BL.PostManager;

public class PostManager : IPostManager
{
    private readonly IPostRepository _postRepository;

    public PostManager(IPostRepository postRepository)
    {
        _postRepository = postRepository;
    }

    public Post GetPost(long postId)
    {
        return _postRepository.ReadPost(postId);
    }

    public void RemovePost(Post post)
    {
        _postRepository.DeletePost(post);
    }

    public Post AddPost(long id, string title, string content, bool isPublic)
    {
        Post post = new Post
        {
            PanelPageId = id,
            Title = title,
            Content = content,
            IsPublic = isPublic,
            CreatedAt = DateTime.UtcNow
        };
        _postRepository.CreatePost(post);
        return post;
    }

    public IEnumerable<Post> GetPostsByPanelPage(long panelPageId)
    {
        return _postRepository.ReadPostsByPanelPage(panelPageId);
    }

    public Post UpdatePost(long id, string title, string content, bool isPublic)
    {
        var editPost = _postRepository.ReadPost(id);
        
        editPost.Title = title;
        editPost.Content = content;
        editPost.IsPublic = isPublic;

        _postRepository.UpdatePost(editPost);
        return editPost;
    }
}