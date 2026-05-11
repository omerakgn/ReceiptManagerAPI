namespace ReceiptManager.Domain.DTOs;

// Aylık gider özeti
public record MonthlyExpenseDto(
    int Year,
    int Month,
    string MonthName,
    decimal TotalAmount,
    int ReceiptCount
);

// Mağazaya göre harcama
public record StoreExpenseDto(
    string StoreName,
    decimal TotalAmount,
    int ReceiptCount,
    DateTime LastVisit
);

// Tarih bazlı gider (günlük)
public record DailyExpenseDto(
    DateTime Date,
    decimal TotalAmount,
    int ReceiptCount
);

// Kategori bazlı harcama (ileride dolu gelecek, şimdilik null)
public record CategoryExpenseDto(
    string? Category,
    decimal TotalAmount,
    int ProductCount
);

// Dashboard ana özet — tek istekte her şey
public record DashboardSummaryDto(
    decimal CurrentMonthTotal,
    decimal LastMonthTotal,
    decimal ChangePercentage,
    int TotalReceiptCount,
    string? MostVisitedStore,
    List<MonthlyExpenseDto> Last6MonthsExpense,
    List<StoreExpenseDto> TopStores,
    List<DailyExpenseDto> Last30DaysExpense
);