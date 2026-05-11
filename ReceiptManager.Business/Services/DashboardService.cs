using ReceiptManager.Domain.DTOs;
using ReceiptManager.Domain.Interfaces;

namespace ReceiptManager.Business.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardService(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    public Task<DashboardSummaryDto> GetSummaryAsync(string userId) =>
        _dashboardRepository.GetSummaryAsync(userId);

    public Task<IEnumerable<MonthlyExpenseDto>> GetMonthlyExpensesAsync(int? year, string userId) =>
        _dashboardRepository.GetMonthlyExpensesAsync(year ?? DateTime.UtcNow.Year, userId);

    public Task<IEnumerable<StoreExpenseDto>> GetStoreExpensesAsync(
        DateTime? start, DateTime? end, string userId) =>
        _dashboardRepository.GetStoreExpensesAsync(start, end, userId);

    public Task<IEnumerable<DailyExpenseDto>> GetDailyExpensesAsync(
        DateTime? start, DateTime? end, string userId)
    {
        var endDate = end ?? DateTime.UtcNow;
        var startDate = start ?? endDate.AddDays(-30);
        return _dashboardRepository.GetDailyExpensesAsync(startDate, endDate, userId);
    }

    public Task<IEnumerable<CategoryExpenseDto>> GetCategoryExpensesAsync(
        DateTime? start, DateTime? end, string userId) =>
        _dashboardRepository.GetCategoryExpensesAsync(start, end, userId);
}