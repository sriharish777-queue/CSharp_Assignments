using SupportTicketApp.Models;

namespace SupportTicketApp.Interfaces;

public interface ITicketWriter
{
    Task WriteAsync(IEnumerable<Ticket> tickets, string path);
    
}


