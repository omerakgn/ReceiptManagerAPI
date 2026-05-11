using Microsoft.EntityFrameworkCore;
using ReceiptManager.Domain.Entities;
using ReceiptManager.Domain.Interfaces;

namespace ReceiptManager.Repository.Repositories;

public class ReceiptRepository : Repository<Receipt>, IReceiptRepository
{
    public ReceiptRepository(AppDbContext context) : base(context) { }

    public async Task<Receipt?> GetWithItemsAsync(Guid id, string userId) =>
        await _dbSet
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.Id == id && r.UserId == userId);

    public async Task<IEnumerable<Receipt>> GetAllWithItemsAsync(string userId) =>
        await _dbSet
            .Include(r => r.Items)
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Receipt>> GetByStoreNameAsync(string storeName, string userId) =>
        await _dbSet
            .Include(r => r.Items)
            .Where(r => r.UserId == userId &&
                        r.StoreName != null &&
                        EF.Functions.ILike(r.StoreName, $"%{storeName}%"))
            .OrderByDescending(r => r.ReceiptDate)  
            .ToListAsync();

    public async Task<IEnumerable<Receipt>> GetByDateRangeAsync(DateTime start, DateTime end, string userId) =>
        await _dbSet
            .Include(r => r.Items)
            .Where(r => r.UserId == userId &&
                        r.ReceiptDate >= start &&
                        r.ReceiptDate <= end)
            .OrderByDescending(r => r.ReceiptDate)
            .ToListAsync();
}