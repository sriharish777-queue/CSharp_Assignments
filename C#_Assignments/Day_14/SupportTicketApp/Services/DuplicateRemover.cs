using System;
using SupportTicketApp.Models;

namespace SupportTicketApp.Services;

public class DuplicateRemover
{
    public static List<Ticket> RemoveDuplicates(IEnumerable<Ticket> tickets)
    {
        var seen = new HashSet<(string UserId, string Summary)>();
        var result = new List<Ticket>();

        // Sort by creation time first, so the earliest ticket for each
        // (user, summary) pair is the first one the HashSet sees.
        foreach (var ticket in tickets.OrderBy(t => t.CreatedAt))
        {
            // HashSet.Add returns false if the key already exists.
            if (seen.Add((ticket.UserId, ticket.Summary)))
                result.Add(ticket);
        }

        return result;
    }
}
