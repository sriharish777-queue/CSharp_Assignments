using System;
using SupportTicketApp.Interfaces;
using SupportTicketApp.Models;

namespace SupportTicketApp.Services;

public class CsvTicketWriter:ITicketWriter
{
     public async Task WriteAsync(IEnumerable<Ticket> tickets, string path)
    {
        await using var writer = new StreamWriter(path);
        await writer.WriteLineAsync("TicketNumber,UserId,Summary,Priority,CreatedAt");

        foreach (var t in tickets)
        {
            var line = string.Join(",",
                t.TicketNumber,
                CsvLine.Escape(t.UserId),
                CsvLine.Escape(t.Summary),      // this is where commas and quotes can appear
                t.Priority,
                t.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));

            await writer.WriteLineAsync(line);
        }
    }
}
