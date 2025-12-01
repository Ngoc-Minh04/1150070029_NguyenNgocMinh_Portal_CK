using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public ProductsController(MyApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12)
    {
        var query = _context.SanPhams
            .Include(p => p.DanhMuc)
            .Where(p => p.TrangThai == true);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.TenSanPham.Contains(search));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.DanhMucId == categoryId.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.NgayThem)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(new { total, page, pageSize, items });
    }

    [HttpGet("featured")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeatured()
    {
        // Demo: lấy 8 sản phẩm mới nhất làm "featured"
        var items = await _context.SanPhams
            .Where(p => p.TrangThai == true)
            .OrderByDescending(p => p.NgayThem)
            .Take(8)
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("new")]
    [AllowAnonymous]
    public async Task<IActionResult> GetNew()
    {
        var items = await _context.SanPhams
            .Where(p => p.TrangThai == true)
            .OrderByDescending(p => p.NgayThem)
            .Take(12)
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("category/{categoryId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByCategory(int categoryId)
    {
        var items = await _context.SanPhams
            .Where(p => p.TrangThai == true && p.DanhMucId == categoryId)
            .OrderByDescending(p => p.NgayThem)
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _context.SanPhams
            .Include(p => p.DanhMuc)
            .FirstOrDefaultAsync(p => p.Id == id && p.TrangThai == true);

        if (product == null) return NotFound();
        return Ok(product);
    }

    public class ProductRequest
    {
        public string TenSanPham { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public string? HinhAnh { get; set; }
        public int? DanhMucId { get; set; }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Seller")]
    public async Task<IActionResult> Create([FromBody] ProductRequest request)
    {
        var product = new SanPham
        {
            TenSanPham = request.TenSanPham,
            MoTa = request.MoTa,
            Gia = request.Gia,
            SoLuong = request.SoLuong,
            HinhAnh = request.HinhAnh,
            DanhMucId = request.DanhMucId,
            TrangThai = true,
            NgayThem = DateTime.Now
        };

        _context.SanPhams.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Seller")]
    public async Task<IActionResult> Update(int id, [FromBody] ProductRequest request)
    {
        var product = await _context.SanPhams.FindAsync(id);
        if (product == null) return NotFound();

        product.TenSanPham = request.TenSanPham;
        product.MoTa = request.MoTa;
        product.Gia = request.Gia;
        product.SoLuong = request.SoLuong;
        product.HinhAnh = request.HinhAnh;
        product.DanhMucId = request.DanhMucId;

        await _context.SaveChangesAsync();
        return Ok(product);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Seller")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.SanPhams.FindAsync(id);
        if (product == null) return NotFound();

        // Xóa mềm: set TrangThai = false
        product.TrangThai = false;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    public class UpdateStockRequest
    {
        public int SoLuong { get; set; }
    }

    [HttpPatch("{id}/stock")]
    [Authorize(Roles = "Admin,Seller")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] UpdateStockRequest request)
    {
        var product = await _context.SanPhams.FindAsync(id);
        if (product == null) return NotFound();

        product.SoLuong = request.SoLuong;
        await _context.SaveChangesAsync();

        return Ok(product);
    }
}


