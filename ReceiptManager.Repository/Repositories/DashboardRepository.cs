using Microsoft.EntityFrameworkCore;
using ReceiptManager.Domain.DTOs;
using ReceiptManager.Domain.Interfaces;

namespace ReceiptManager.Repository.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;

    public DashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MonthlyExpenseDto>> GetMonthlyExpensesAsync(int year, string userId)
    {
        var data = await _context.Receipts
            .Where(r => r.UserId == userId &&
                        r.ReceiptDate.HasValue &&
                        r.ReceiptDate.Value.Year == year)
            .GroupBy(r => new { r.ReceiptDate!.Value.Year, r.ReceiptDate.Value.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                TotalAmount = g.SelectMany(r => r.Items).Sum(i => i.ProductAmount),
                ReceiptCount = g.Count()
            })
            .OrderBy(x => x.Month)
            .ToListAsync();

        return data.Select(x => new MonthlyExpenseDto(
            x.Year,
            x.Month,
            new DateTime(x.Year, x.Month, 1).ToString("MMMM"),
            x.TotalAmount,
            x.ReceiptCount
        ));
    }

    public async Task<IEnumerable<StoreExpenseDto>> GetStoreExpensesAsync(
        DateTime? start, DateTime? end, string userId)
    {
        var query = _context.Receipts
            .Where(r => r.UserId == userId && r.StoreName != null);

        if (start.HasValue)
            query = query.Where(r => r.ReceiptDate >= start);
        if (end.HasValue)
            query = query.Where(r => r.ReceiptDate <= end);

        var data = await query
            .GroupBy(r => r.StoreName)
            .Select(g => new
            {
                StoreName = g.Key!,
                TotalAmount = g.SelectMany(r => r.Items).Sum(i => i.ProductAmount),
                ReceiptCount = g.Count(),
                LastVisit = g.Max(r => r.ReceiptDate)
            })
            .OrderByDescending(x => x.TotalAmount)
            .ToListAsync();

        return data.Select(x => new StoreExpenseDto(
            x.StoreName,
            x.TotalAmount,
            x.ReceiptCount,
            x.LastVisit ?? DateTime.UtcNow
        ));
    }

    public async Task<IEnumerable<DailyExpenseDto>> GetDailyExpensesAsync(
        DateTime start, DateTime end, string userId)
    {
        var data = await _context.Receipts
            .Where(r => r.UserId == userId &&
                        r.ReceiptDate >= start &&
                        r.ReceiptDate <= end)
            .GroupBy(r => r.ReceiptDate!.Value.Date)
            .Select(g => new
            {
                Date = g.Key,
                TotalAmount = g.SelectMany(r => r.Items).Sum(i => i.ProductAmount),
                ReceiptCount = g.Count()
            })
            .OrderBy(x => x.Date)
            .ToListAsync();

        return data.Select(x => new DailyExpenseDto(
            x.Date,
            x.TotalAmount,
            x.ReceiptCount
        ));
    }

    public async Task<IEnumerable<CategoryExpenseDto>> GetCategoryExpensesAsync(
        DateTime? start, DateTime? end, string userId)
    {
        var query = _context.ReceiptItems
            .Where(i => i.Receipt.UserId == userId);

        if (start.HasValue)
            query = query.Where(i => i.Receipt.ReceiptDate >= start);
        if (end.HasValue)
            query = query.Where(i => i.Receipt.ReceiptDate <= end);

        var data = await query
            .GroupBy(i => i.Category)
            .Select(g => new
            {
                Category = g.Key,
                TotalAmount = g.Sum(i => i.ProductAmount),
                ProductCount = g.Count()
            })
            .OrderByDescending(x => x.TotalAmount)
            .ToListAsync();

        return data.Select(x => new CategoryExpenseDto(
            x.Category,
            x.TotalAmount,
            x.ProductCount
        ));
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(string userId)
    {
        var now = DateTime.UtcNow;
        var currentMonthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var lastMonthStart = currentMonthStart.AddMonths(-1);
        var last30Days = now.AddDays(-30);
        var last6MonthsStart = currentMonthStart.AddMonths(-5);

        var currentMonthTotal = await _context.Receipts
            .Where(r => r.UserId == userId && r.ReceiptDate >= currentMonthStart)
            .SelectMany(r => r.Items)
            .SumAsync(i => (decimal?)i.ProductAmount) ?? 0;

        var lastMonthTotal = await _context.Receipts
            .Where(r => r.UserId == userId &&
                        r.ReceiptDate >= lastMonthStart &&
                        r.ReceiptDate < currentMonthStart)
            .SelectMany(r => r.Items)
            .SumAsync(i => (decimal?)i.ProductAmount) ?? 0;

        var changePercentage = lastMonthTotal == 0 ? 0 :
            Math.Round((currentMonthTotal - lastMonthTotal) / lastMonthTotal * 100, 1);

        var totalReceiptCount = await _context.Receipts
            .CountAsync(r => r.UserId == userId);

        var mostVisitedStore = await _context.Receipts
            .Where(r => r.UserId == userId && r.StoreName != null)
            .GroupBy(r => r.StoreName)
            .OrderByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefaultAsync();

        var last6Months = await _context.Receipts
            .Where(r => r.UserId == userId && r.ReceiptDate >= last6MonthsStart)
            .GroupBy(r => new { r.ReceiptDate!.Value.Year, r.ReceiptDate.Value.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                TotalAmount = g.SelectMany(r => r.Items).Sum(i => i.ProductAmount),
                ReceiptCount = g.Count()
            })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToListAsync();

        var topStores = await _context.Receipts
            .Where(r => r.UserId == userId && r.StoreName != null)
            .GroupBy(r => r.StoreName)
            .Select(g => new
            {
                StoreName = g.Key!,
                TotalAmount = g.SelectMany(r => r.Items).Sum(i => i.ProductAmount),
                ReceiptCount = g.Count(),
                LastVisit = g.Max(r => r.ReceiptDate)
            })
            .OrderByDescending(x => x.TotalAmount)
            .Take(5)
            .ToListAsync();

        var last30DaysData = await _context.Receipts
            .Where(r => r.UserId == userId && r.ReceiptDate >= last30Days)
            .GroupBy(r => r.ReceiptDate!.Value.Date)
            .Select(g => new
            {
                Date = g.Key,
                TotalAmount = g.SelectMany(r => r.Items).Sum(i => i.ProductAmount),
                ReceiptCount = g.Count()
            })
            .OrderBy(x => x.Date)
            .ToListAsync();

        return new DashboardSummaryDto(
            currentMonthTotal,
            lastMonthTotal,
            changePercentage,
            totalReceiptCount,
            mostVisitedStore,
            last6Months.Select(x => new MonthlyExpenseDto(
                x.Year, x.Month,
                new DateTime(x.Year, x.Month, 1).ToString("MMMM"),
                x.TotalAmount, x.ReceiptCount)).ToList(),
            topStores.Select(x => new StoreExpenseDto(
                x.StoreName, x.TotalAmount, x.ReceiptCount,
                x.LastVisit ?? DateTime.UtcNow)).ToList(),
            last30DaysData.Select(x => new DailyExpenseDto(
                x.Date, x.TotalAmount, x.ReceiptCount)).ToList()
        );
    }
}