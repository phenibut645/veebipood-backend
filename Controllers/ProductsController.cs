using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using veebipood.Data;
using veebipood.Models;

namespace veebipood.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly WebShopContext _context;
        public ProductsController(WebShopContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _context.Products.Include(p => p.Category).ToListAsync());

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (product.Price <= 0) return BadRequest("Цена должна быть больше 0.");
            if (product.ExpirationDate < DateTime.Now) return BadRequest("Дата истечения не может быть в прошлом.");

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return Ok(product);
        }

        [HttpGet("expired")]
        public async Task<IActionResult> GetExpired() =>
            Ok(await _context.Products.Where(p => p.ExpirationDate < DateTime.Now).ToListAsync());

        [HttpGet("active")]
        public async Task<IActionResult> GetActive() =>
            Ok(await _context.Products.Where(p => p.IsActive).ToListAsync());

        [HttpGet("inactive")]
        public async Task<IActionResult> GetInactive() =>
            Ok(await _context.Products.Where(p => !p.IsActive).ToListAsync());

        [HttpGet("total-cost")]
        public async Task<IActionResult> GetTotalCost() =>
            Ok(await _context.Products.SumAsync(p => p.Price * p.Stock));

        [HttpGet("expired-total-cost")]
        public async Task<IActionResult> GetExpiredTotalCost() =>
            Ok(await _context.Products.Where(p => p.ExpirationDate < DateTime.Now).SumAsync(p => p.Price * p.Stock));
    }


}
