using ReceiptManager.Domain.DTOs;
using ReceiptManager.Domain.Entities;
using ReceiptManager.Domain.Interfaces;

namespace ReceiptManager.Business.Services;

public class ReceiptService : IReceiptService
{
    private readonly IReceiptRepository _receiptRepository;
    private readonly FastApiService _fastApiService;
    public ReceiptService(IReceiptRepository receiptRepository, FastApiService fastApiService)
    {
        _receiptRepository = receiptRepository;
        _fastApiService = fastApiService;

    }

    public async Task<ReceiptResponseDto> CreateFromApiAsync(ReceiptFromApiDto dto, string userId)
    {
        DateTime? receiptDate = null;
        if (!string.IsNullOrEmpty(dto.Date))
        {
            var formats = new[]
            {
                "dd/MM/yyyy", "d/MM/yyyy", "dd/M/yyyy", "d/M/yyyy",
                "dd.MM.yyyy", "d.MM.yyyy", "dd.M.yyyy", "d.M.yyyy",
                "dd-MM-yyyy", "d-MM-yyyy",
                "yyyy-MM-dd", "yyyy/MM/dd", "yyyy.MM.dd",
                "dd MM yyyy", "dd MMMM yyyy", "dd MMM yyyy",
                "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-ddTHH:mm:ssZ"
            };

            if (DateTime.TryParseExact(dto.Date, formats,
                    new System.Globalization.CultureInfo("tr-TR"),
                    System.Globalization.DateTimeStyles.None,
                    out var parsedDate))
            {
                receiptDate = DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);
            }
            else if (DateTime.TryParse(dto.Date,
                    new System.Globalization.CultureInfo("tr-TR"),
                    System.Globalization.DateTimeStyles.None,
                    out var fallbackDate))
            {
                receiptDate = DateTime.SpecifyKind(fallbackDate, DateTimeKind.Utc);
            }
        }

        var receipt = new Receipt
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            StoreName = dto.StoreName,
            ReceiptDate = receiptDate,
            Items = dto.Products.Select(p => new ReceiptItem
            {
                Id = Guid.NewGuid(),
                ProductName = p.ProductName,
                ProductAmount = ParseAmount(p.ProductAmount),
                Category = null
            }).ToList()
        };

        await _receiptRepository.AddAsync(receipt);
        await _receiptRepository.SaveChangesAsync();

        return ToResponseDto(receipt);
    }

    public async Task<ReceiptResponseDto?> GetByIdAsync(Guid id, string userId)
    {
        var receipt = await _receiptRepository.GetWithItemsAsync(id, userId);
        return receipt == null ? null : ToResponseDto(receipt);
    }

    public async Task<IEnumerable<ReceiptResponseDto>> GetAllAsync(string userId)
    {
        var receipts = await _receiptRepository.GetAllWithItemsAsync(userId);
        return receipts.Select(ToResponseDto);
    }

    public async Task<IEnumerable<ReceiptSummaryDto>> GetAllSummaryAsync(string userId)
    {
        var receipts = await _receiptRepository.GetAllWithItemsAsync(userId);
        return receipts.Select(r => new ReceiptSummaryDto(
            r.Id,
            r.StoreName,
            r.ReceiptDate,
            r.CreatedAt,
            r.Items.Count
        ));
    }
    public async Task<IEnumerable<ReceiptResponseDto>> GetByStoreNameAsync(string storeName, string userId)
    {
        var receipts = await _receiptRepository.GetByStoreNameAsync(storeName, userId);
        return receipts.Select(ToResponseDto);
    }

    public async Task<IEnumerable<ReceiptResponseDto>> GetByDateRangeAsync(
        DateTime start, DateTime end, string userId)
    {
        var receipts = await _receiptRepository.GetByDateRangeAsync(start, end, userId);
        return receipts.Select(ToResponseDto);
    }

    public async Task<ReceiptResponseDto> UpdateAsync(Guid id, UpdateReceiptDto dto, string userId)
    {
        var receipt = await _receiptRepository.GetWithItemsAsync(id, userId);
        if (receipt == null) throw new KeyNotFoundException($"{id} bulunamadı.");

        receipt.StoreName = dto.StoreName ?? receipt.StoreName;
        receipt.ReceiptDate = dto.ReceiptDate ?? receipt.ReceiptDate;

        if (dto.Items != null)
        {
            foreach (var itemDto in dto.Items)
            {
                var existing = receipt.Items.FirstOrDefault(i => i.Id == itemDto.Id);
                if (existing == null) continue;

                existing.ProductName = itemDto.ProductName;
                existing.ProductAmount = itemDto.ProductAmount;
            }
        }

        await _receiptRepository.UpdateAsync(receipt);
        await _receiptRepository.SaveChangesAsync();

        return ToResponseDto(receipt);
    }

    public async Task DeleteAsync(Guid id, string userId)
    {
        var receipt = await _receiptRepository.GetWithItemsAsync(id, userId);
        if (receipt == null) throw new KeyNotFoundException($"{id} bulunamadı.");

        await _receiptRepository.DeleteAsync(id);
        await _receiptRepository.SaveChangesAsync();
    }
    
    public async Task<ReceiptResponseDto> ProcessReceiptImageAsync(
    Stream imageStream, string fileName, string contentType, string userId)
    {
        var jsonResponse = await _fastApiService.ExtractReceiptDataAsync(imageStream, fileName, contentType);

        var options = new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var dto = System.Text.Json.JsonSerializer.Deserialize<ReceiptFromApiDto>(jsonResponse, options)
            ?? throw new Exception("FastAPI geçersiz veri döndürdü.");

        return await CreateFromApiAsync(dto, userId);
    }
    private static decimal ParseAmount(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0;

        var cleaned = value
            .Replace("TL", "")
            .Replace("₺", "")
            .Replace(" ", "")
            .Replace(",", ".")
            .Trim();

        return decimal.TryParse(cleaned,
            System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture,
            out var result) ? result : 0;
    }

    private static ReceiptResponseDto ToResponseDto(Receipt r) => new(
        r.Id,
        r.StoreName,
        r.ReceiptDate,
        r.CreatedAt,
        r.Items.Select(i => new ReceiptItemResponseDto(
            i.Id,
            i.ProductName,
            i.ProductAmount,
            i.Category
        )).ToList()
    );
}