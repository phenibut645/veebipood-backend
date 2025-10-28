using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using veebipood.Data;

[Route("api/[controller]")]
[ApiController]
public class InvoicesController : ControllerBase
{
    private readonly WebShopContext _context;
    public InvoicesController(WebShopContext context) => _context = context;

    [HttpGet("unpaid")]
    public async Task<IActionResult> GetAllUnpaid() =>
        Ok(await _context.Invoices.Include(i => i.PaymentStatus)
            .Where(i => !i.PaymentStatus.IsPaid).ToListAsync());

    [HttpGet("unpaid/overdue")]
    public async Task<IActionResult> GetAllUnpaidOverdue() =>
        Ok(await _context.Invoices.Include(i => i.PaymentStatus)
            .Where(i => !i.PaymentStatus.IsPaid && i.PaymentStatus.DueDate < DateTime.Now).ToListAsync());

    [HttpGet("client/{clientId}/unpaid")]
    public async Task<IActionResult> GetClientUnpaid(int clientId) =>
        Ok(await _context.Invoices.Include(i => i.PaymentStatus)
            .Where(i => i.ClientId == clientId && !i.PaymentStatus.IsPaid).ToListAsync());

    [HttpGet("client/{clientId}/unpaid/overdue")]
    public async Task<IActionResult> GetClientUnpaidOverdue(int clientId) =>
        Ok(await _context.Invoices.Include(i => i.PaymentStatus)
            .Where(i => i.ClientId == clientId && !i.PaymentStatus.IsPaid && i.PaymentStatus.DueDate < DateTime.Now)
            .ToListAsync());

    [HttpGet("client/{clientId}/all")]
    public async Task<IActionResult> GetClientAll(int clientId) =>
        Ok(await _context.Invoices.Where(i => i.ClientId == clientId).ToListAsync());

    [HttpGet("client/{clientId}/total")]
    public async Task<IActionResult> GetClientTotal(int clientId) =>
        Ok(await _context.Invoices.Where(i => i.ClientId == clientId).SumAsync(i => i.TotalAmount));
}

