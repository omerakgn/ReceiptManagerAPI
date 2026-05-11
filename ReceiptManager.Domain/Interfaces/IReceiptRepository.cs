using ReceiptManager.Domain.Entities;

namespace ReceiptManager.Domain.Interfaces;

public interface IReceiptRepository : IRepository<Receipt>
{
    Task<Receipt?> GetWithItemsAsync(Guid id, string userId);
    Task<IEnumerable<Receipt>> GetAllWithItemsAsync(string userId);
    Task<IEnumerable<Receipt>> GetByStoreNameAsync(string storeName, string userId);
    Task<IEnumerable<Receipt>> GetByDateRangeAsync(DateTime start, DateTime end, string userId);
}