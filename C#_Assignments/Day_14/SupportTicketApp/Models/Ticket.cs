namespace SupportTicketApp.Models;

public class Ticket
{
    public int TicketNumber { get; set; }
    public string UserId { get; set; } = "";
    public string Summary { get; set; } = "";
    public int Priority { get; set; }        
    public DateTime CreatedAt { get; set; }
}
