// DTOs.cs
namespace ReceiptManager.Domain.DTOs;

// FastAPI'den gelecek JSON bu yapıda olacak
// DashboardDtos.cs — ReceiptFromApiDto güncelle
public record ReceiptFromApiDto(
    string? StoreName,
    string? Date,              // DateTime yerine string
    List<ReceiptItemFromApiDto> Products
);
public record ReceiptItemFromApiDto(
    string ProductName,
    string ProductAmount
);

// Güncelleme için
public record UpdateReceiptItemDto(
    Guid Id,
    string ProductName,
    decimal ProductAmount
);

public record UpdateReceiptDto(
    string? StoreName,
    DateTime? ReceiptDate,
    List<UpdateReceiptItemDto>? Items
);

// Response DTO'ları
public record ReceiptItemResponseDto(
    Guid Id,
    string ProductName,
    decimal ProductAmount,
    string? Category
);

public record ReceiptResponseDto(
    Guid Id,
    string? StoreName,
    DateTime? ReceiptDate,
    DateTime CreatedAt,
    List<ReceiptItemResponseDto> Items
);

public record ReceiptSummaryDto(
    Guid Id,
    string? StoreName,
    DateTime? ReceiptDate,
    DateTime CreatedAt,
    int ItemCount
);