using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReceiptManager.Domain.Interfaces;
using System.Security.Claims;

namespace ReceiptManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public DashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    private string GetUserId() =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException();

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary() =>
        Ok(await _dashboardService.GetSummaryAsync(GetUserId()));

    [HttpGet("monthly")]
    public async Task<IActionResult> GetMonthly([FromQuery] int? year) =>
        Ok(await _dashboardService.GetMonthlyExpensesAsync(year, GetUserId()));

    [HttpGet("stores")]
    public async Task<IActionResult> GetStores(
        [FromQuery] DateTime? start,
        [FromQuery] DateTime? end) =>
        Ok(await _dashboardService.GetStoreExpensesAsync(start, end, GetUserId()));

    [HttpGet("daily")]
    public async Task<IActionResult> GetDaily(
        [FromQuery] DateTime? start,
        [FromQuery] DateTime? end) =>
        Ok(await _dashboardService.GetDailyExpensesAsync(start, end, GetUserId()));

    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories(
        [FromQuery] DateTime? start,
        [FromQuery] DateTime? end) =>
        Ok(await _dashboardService.GetCategoryExpensesAsync(start, end, GetUserId()));
}