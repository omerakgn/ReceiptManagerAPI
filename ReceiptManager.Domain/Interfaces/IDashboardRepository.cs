using ReceiptManager.Domain.DTOs;

namespace ReceiptManager.Domain.Interfaces;

public interface IDashboardRepository
{
    Task<IEnumerable<MonthlyExpenseDto>> GetMonthlyExpensesAsync(int year, string userId);
    Task<IEnumerable<StoreExpenseDto>> GetStoreExpensesAsync(DateTime? start, DateTime? end, string userId);
    Task<IEnumerable<DailyExpenseDto>> GetDailyExpensesAsync(DateTime start, DateTime end, string userId);
    Task<IEnumerable<CategoryExpenseDto>> GetCategoryExpensesAsync(DateTime? start, DateTime? end, string userId);
    Task<DashboardSummaryDto> GetSummaryAsync(string userId);
}