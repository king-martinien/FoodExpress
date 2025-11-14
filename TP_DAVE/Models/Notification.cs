namespace TP_DAVE.Models;

public class Notification
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public bool IsRead { get; set; }
    public string Type { get; set; } = string.Empty; // "order", "promotion", "system"
}

