using System.Globalization;
using SupportTicketApp.Interfaces;
using SupportTicketApp.Models;

namespace SupportTicketApp.Services;

public class CsvTicketReader: ITicketReader
{
     public async Task<List<Ticket>> ReadAsync(string path)
    {
        var tickets = new List<Ticket>();

        using var reader = new StreamReader(path);
        await reader.ReadLineAsync();          // skip the header line

        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            var f = CsvLine.Split(line);

            tickets.Add(new Ticket
            {
                TicketNumber = int.Parse(f[0]),
                UserId = f[1],
                Summary = f[2],
                Priority = int.Parse(f[3]),
                CreatedAt = DateTime.Parse(f[4], CultureInfo.InvariantCulture)
            });
        }

        return tickets;
    }
}
