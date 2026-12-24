using System.Text.Json;
using SupportTicketApp.Interfaces;
using SupportTicketApp.Models;

namespace SupportTicketApp.Services;

public class JsonTicketStore : ITicketWriter 
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task WriteAsync(IEnumerable<Ticket> tickets, string path)
    {
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, tickets, Options);
    }

    public async Task<List<Ticket>> ReadAsync(string path)
    {
        await using var stream = File.OpenRead(path);
        return await JsonSerializer.DeserializeAsync<List<Ticket>>(stream, Options) ?? new();
    }
}
