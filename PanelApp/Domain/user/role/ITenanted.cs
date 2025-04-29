namespace PanelApp.BL.Domain.user.role;

public interface ITenanted
{
    public string TenantId { get; set; }
}