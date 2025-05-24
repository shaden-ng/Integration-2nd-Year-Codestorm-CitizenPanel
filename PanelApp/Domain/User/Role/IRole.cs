namespace PanelApp.BL.Domain.User.Role;

public interface IRole: IRoleOwner
{
    public String Username { get; set; }
    public String Password { get; set; }
    
}