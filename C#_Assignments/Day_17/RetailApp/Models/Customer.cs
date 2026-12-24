namespace RetailApp.Models;

public class Customer
{
    public int Id { get; set; }

    public string Name
    {
        get => field;
        set => field = value.Trim();
    } = string.Empty;

    public string Email
    {
        get => field;
        set => field = value.Trim().ToLowerInvariant();
    } = string.Empty;

    public Address? Address { get; set; }
}