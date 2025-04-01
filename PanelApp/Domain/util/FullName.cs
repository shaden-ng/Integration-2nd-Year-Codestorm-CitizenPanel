namespace PanelApp.BL.Domain.util;

public class FullName
{
    public long Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public override string ToString()
    {
        return FirstName + " " + LastName;
    }
    //Why does this exist?
}