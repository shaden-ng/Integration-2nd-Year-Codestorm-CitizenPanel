namespace PanelApp.BL.Domain.user.role;

public interface IRole: IRoleOwner
{
    public String Username { get; set; }
    public String Password { get; set; }
    
}