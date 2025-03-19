using PanelApp.BL.Domain.user;
using PanelApp.DAL.userRepository;

namespace PanelApp.BL.userManager;

public class UserManager: IUserManager
{
    private readonly IUserRepository _userRepository;

    public UserManager(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public PanelMember GetPanelMemberById(long id)
    {
        return _userRepository.ReadPanelMemberById(id);
    }
}