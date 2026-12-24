using SupportTicketApp.Models;

namespace SupportTicketApp.Interfaces;

public interface ITicketReader
{
    Task<List<Ticket>> ReadAsync(string path);
    
}

