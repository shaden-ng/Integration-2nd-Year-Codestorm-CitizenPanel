using PanelApp.BL.Domain.Util;

namespace PanelApp.BL.Domain.User;

public interface IAccountDetails
{
    public FullName Name { get; set; }
    // public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int Age { get; }
}