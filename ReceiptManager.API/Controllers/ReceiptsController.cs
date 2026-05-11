using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReceiptManager.Domain.DTOs;
using ReceiptManager.Domain.Interfaces;
using System.Security.Claims;

namespace ReceiptManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReceiptController : ControllerBase
{
    private readonly IReceiptService _receiptService;

    public ReceiptController(IReceiptService receiptService)
    {
        _receiptService = receiptService;
    }

    private string GetUserId() =>
        User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? throw new UnauthorizedAccessException();

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _receiptService.GetAllAsync(GetUserId()));

    [HttpGet("summary")]
    public async Task<IActionResult> GetAllSummary() =>
        Ok(await _receiptService.GetAllSummaryAsync(GetUserId()));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var receipt = await _receiptService.GetByIdAsync(id, GetUserId());
        return receipt == null ? NotFound() : Ok(receipt);
    }

    [HttpGet("store/{storeName}")]
    public async Task<IActionResult> GetByStoreName(string storeName) =>
        Ok(await _receiptService.GetByStoreNameAsync(storeName, GetUserId()));

    [HttpGet("date-range")]
    public async Task<IActionResult> GetByDateRange(
        [FromQuery] string start,
        [FromQuery] string end)
    {
        if (!DateTime.TryParse(start, out var startDate) ||
            !DateTime.TryParse(end, out var endDate))
            return BadRequest(new { message = "Geçersiz tarih formatı." });

        // Günün tamamını kapsaması için
        startDate = DateTime.SpecifyKind(startDate.Date, DateTimeKind.Utc);
        endDate = DateTime.SpecifyKind(endDate.Date.AddDays(1).AddTicks(-1), DateTimeKind.Utc);

        var receipts = await _receiptService.GetByDateRangeAsync(startDate, endDate, GetUserId());
        return Ok(receipts);
    }

    [HttpPost("from-api")]
    public async Task<IActionResult> CreateFromApi([FromBody] ReceiptFromApiDto dto)
    {
        var receipt = await _receiptService.CreateFromApiAsync(dto, GetUserId());
        return CreatedAtAction(nameof(GetById), new { id = receipt.Id }, receipt);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReceiptDto dto)
    {
        try
        {
            var receipt = await _receiptService.UpdateAsync(id, dto, GetUserId());
            return Ok(receipt);
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _receiptService.DeleteAsync(id, GetUserId());
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
    
    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromForm] IFormFile image)
    {
        if (image == null || image.Length == 0)
            return BadRequest(new { message = "Fotoğraf boş olamaz." });

        var allowedTypes = new[] { "image/jpeg", "image/png", "image/jpg", "image/heic" };
        if (!allowedTypes.Contains(image.ContentType.ToLower()))
            return BadRequest(new { message = "Sadece JPG, PNG veya HEIC yükleyebilirsiniz." });

        if (image.Length > 10 * 1024 * 1024)
            return BadRequest(new { message = "Dosya boyutu 10MB'dan büyük olamaz." });

        try
        {
            using var stream = image.OpenReadStream();
            var receipt = await _receiptService.ProcessReceiptImageAsync(
                stream,
                image.FileName,
                image.ContentType,
                GetUserId()
            );
            return CreatedAtAction(nameof(GetById), new { id = receipt.Id }, receipt);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = ex.Message });
        }
    }
}