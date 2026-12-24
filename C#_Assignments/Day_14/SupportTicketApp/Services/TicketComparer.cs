using System;
using SupportTicketApp.Models;

namespace SupportTicketApp.Services;

public class TicketComparer : IComparer<Ticket>
{
        public int Compare(Ticket? x, Ticket? y)
    {
        // 1. Priority descending: higher priority comes first
        int result = y!.Priority.CompareTo(x!.Priority);
        if (result != 0)
            return result;

        // 2. Creation time ascending: older tickets come first
        return x.CreatedAt.CompareTo(y.CreatedAt);
    }
}
