using System;
using SupportTicketApp.Models;

namespace SupportTicketApp.Services;

public class TicketWorkQueue
{
    public static PriorityQueue<Ticket, (int NegPriority, DateTime CreatedAt, int TicketNumber)> Build(
        IEnumerable<Ticket> tickets)
    {
        var queue = new PriorityQueue<Ticket, (int, DateTime, int)>();

        foreach (var t in tickets)
            queue.Enqueue(t, (-t.Priority, t.CreatedAt, t.TicketNumber));

        return queue;
    }

    public static List<Ticket> Drain(PriorityQueue<Ticket, (int, DateTime, int)> queue)
    {
        var ordered = new List<Ticket>();

        while (queue.Count > 0)
            ordered.Add(queue.Dequeue());

        return ordered;
    }
}
