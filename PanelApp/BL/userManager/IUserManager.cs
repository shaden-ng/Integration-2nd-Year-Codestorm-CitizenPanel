using PanelApp.BL.Domain.user;

namespace PanelApp.BL.userManager;


public interface IUserManager
{
    public PanelMember GetPanelMemberById(long id);
}