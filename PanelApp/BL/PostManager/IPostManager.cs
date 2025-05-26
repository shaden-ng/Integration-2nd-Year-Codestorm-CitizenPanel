using PanelApp.BL.Domain.CitizenPanel;
using PanelApp.BL.Domain.Meeting;

namespace PanelApp.BL.PostManager;

public interface IPostManager
{
    public Post GetPost(long postId);
    public void RemovePost(Post post);
    public Post AddPost(long id, string title, string content, bool isPublic);
    public IEnumerable<Post> GetPostsByPanelPage(long panelPageId);
    public Post UpdatePost(long id, string title, string content, bool isPublic);
    public void AddProgressPost(ProgressPost post);
    public IEnumerable<ProgressPost> GetProgressPostsByPanelPage(long panelPageId);
    public ProgressPost GetProgressPost(long postId);
    public void UpdateProgressPost(long progressPostId, string title, string content, Recommendation recommendation,
        bool showChart);
    public void RemoveProgressPost(ProgressPost post);
}