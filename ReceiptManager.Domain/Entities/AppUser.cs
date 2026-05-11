using Microsoft.AspNetCore.Identity;

namespace ReceiptManager.Domain.Entities;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Receipt> Receipts { get; set; } = new();
}