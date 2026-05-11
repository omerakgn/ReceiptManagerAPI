namespace ReceiptManager.Domain.Entities;

public class Receipt
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string? StoreName { get; set; }
    public DateTime? ReceiptDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<ReceiptItem> Items { get; set; } = new();
    public AppUser User { get; set; } = null!;
}