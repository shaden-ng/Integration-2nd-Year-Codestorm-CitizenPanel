namespace PanelApp.BL.Domain.user;

public class PlanningGroupMember: IRole
{
    public int Id { get; set; }
    public string PlanningRole { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
}