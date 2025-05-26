using PanelApp.BL.Domain.util;

namespace PanelApp.BL.Domain.user;

public interface IAccountDetails
{
    public FullName Name { get; set; }
    // public Gender Gender { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int Age { get; }
}