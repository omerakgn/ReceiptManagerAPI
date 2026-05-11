using ReceiptManager.Domain.DTOs;

namespace ReceiptManager.Domain.Interfaces;

public interface IReceiptService
{
    Task<ReceiptResponseDto?> GetByIdAsync(Guid id, string userId);
    Task<IEnumerable<ReceiptResponseDto>> GetAllAsync(string userId);
    Task<IEnumerable<ReceiptSummaryDto>> GetAllSummaryAsync(string userId);
    Task<ReceiptResponseDto> CreateFromApiAsync(ReceiptFromApiDto dto, string userId);
    Task<ReceiptResponseDto> UpdateAsync(Guid id, UpdateReceiptDto dto, string userId);
    Task DeleteAsync(Guid id, string userId);
    Task<IEnumerable<ReceiptResponseDto>> GetByStoreNameAsync(string storeName, string userId);
    Task<IEnumerable<ReceiptResponseDto>> GetByDateRangeAsync(DateTime start, DateTime end, string userId);
    Task<ReceiptResponseDto> ProcessReceiptImageAsync(Stream imageStream, string fileName, string contentType, string userId);
}