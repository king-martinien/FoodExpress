namespace TP_DAVE.Models;

public class Review
{
    public string CustomerName { get; set; } = string.Empty;
    public int Rating { get; set; }
    public string Comment { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    
    public string FormattedDate => Date.ToString("MMM dd, yyyy");
}

