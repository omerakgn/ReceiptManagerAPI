// AppDbContext.cs
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ReceiptManager.Domain.Entities;

namespace ReceiptManager.Repository;

public class AppDbContext : IdentityDbContext<AppUser> // ← DbContext yerine IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Receipt> Receipts => Set<Receipt>();
    public DbSet<ReceiptItem> ReceiptItems => Set<ReceiptItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Receipt>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.StoreName).HasMaxLength(250);

            entity.HasOne(r => r.User)
                  .WithMany(u => u.Receipts)
                  .HasForeignKey(r => r.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ReceiptItem>(entity =>
        {
            entity.HasKey(ri => ri.Id);
            entity.Property(ri => ri.ProductName).HasMaxLength(250).IsRequired();
            entity.Property(ri => ri.ProductAmount).HasColumnType("decimal(18,2)");
            entity.Property(ri => ri.Category).HasMaxLength(100);

            entity.HasOne(ri => ri.Receipt)
                  .WithMany(r => r.Items)
                  .HasForeignKey(ri => ri.ReceiptId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}