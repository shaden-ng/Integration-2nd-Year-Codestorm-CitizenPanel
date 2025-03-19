using PanelApp.BL.Domain.user;

namespace PanelApp.DAL.userRepository;

public interface IUserRepository
{
    public PanelMember ReadPanelMemberById(long id);
    
}