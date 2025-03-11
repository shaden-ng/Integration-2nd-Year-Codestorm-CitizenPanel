namespace PanelApp.BL.Domain.user;

public interface IRole: IRoleOwner
{
    public String Username { get; set; }
    public String Password { get; set; }
}