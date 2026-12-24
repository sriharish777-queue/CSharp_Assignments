using SupportTicketApp.Models;
using SupportTicketApp.Services;

var inputPath = Path.Combine("Data", "tickets.csv");
var jsonPath  = Path.Combine("Data", "queue.json");
var csvPath   = Path.Combine("Data", "queue.csv");

// Task 1: read the CSV asynchronously and remove duplicates
var reader  = new CsvTicketReader();
var tickets = await reader.ReadAsync(inputPath);
var unique  = DuplicateRemover.RemoveDuplicates(tickets);
Console.WriteLine($"Read {tickets.Count} tickets, {unique.Count} after removing duplicates");

// // Task 2: sort by priority, creation time and ticket number
var sorted = TicketSorter.Sort(unique);

// Task 3: put the tickets into a PriorityQueue and drain t in order
var queue   = TicketWorkQueue.Build(sorted);
var ordered = TicketWorkQueue.Drain(queue);

// Task 4: serialize to JSON, deserialize again and verify
var jsonStore = new JsonTicketStore();
await jsonStore.WriteAsync(ordered, jsonPath);
var fromJson = await jsonStore.ReadAsync(jsonPath);

bool same = ordered.Select(t => t.TicketNumber)
                   .SequenceEqual(fromJson.Select(t => t.TicketNumber));
Console.WriteLine(same ? "JSON round-trip verified" : "JSON round-trip FAILED");

// Task 5: write the same data to CSV
await new CsvTicketWriter().WriteAsync(ordered, csvPath);
Console.WriteLine("Wrote queue.json and queue.csv");