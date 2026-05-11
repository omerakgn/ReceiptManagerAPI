namespace ReceiptManager.Domain.Entities;

public class ReceiptItem
{
    public Guid Id { get; set; }
    public Guid ReceiptId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal ProductAmount { get; set; }
    public string? Category { get; set; } = null;
    public Receipt Receipt { get; set; } = null!;
}