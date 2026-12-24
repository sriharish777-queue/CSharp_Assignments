using System;
using SupportTicketApp.Models;

namespace SupportTicketApp.Services;

public class TicketSorter
{
    public static List<Ticket> Sort(IEnumerable<Ticket> tickets) =>
        tickets.OrderBy(t => t, new TicketComparer())   // priority, then creation time
               .ThenBy(t => t.TicketNumber)              // then ticket number
               .ToList();
}
