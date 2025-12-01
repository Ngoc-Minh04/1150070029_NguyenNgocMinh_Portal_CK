using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Seller")]
public class DashboardController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public DashboardController(MyApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var totalOrders = await _context.DonHangs.CountAsync();
        var totalRevenue = await _context.DonHangs
            .Where(o => o.TrangThai == "Hoàn thành")
            .SumAsync(o => o.TongTien ?? 0);

        var totalProducts = await _context.SanPhams.CountAsync();

        return Ok(new
        {
            totalOrders,
            totalRevenue,
            totalProducts
        });
    }

    [HttpGet("revenue")]
    public async Task<IActionResult> GetRevenue([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var query = _context.DonHangs.AsQueryable();

        if (from.HasValue)
        {
            query = query.Where(o => o.NgayDat >= from.Value);
        }

        if (to.HasValue)
        {
            query = query.Where(o => o.NgayDat <= to.Value);
        }

        var totalRevenue = await query
            .Where(o => o.TrangThai == "Hoàn thành")
            .SumAsync(o => o.TongTien ?? 0);

        return Ok(new { totalRevenue });
    }

    [HttpGet("top-products")]
    public async Task<IActionResult> GetTopProducts()
    {
        var topProducts = await _context.ChiTietDonHangs
            .Include(d => d.SanPham)
            .GroupBy(d => d.SanPhamId)
            .Select(g => new
            {
                SanPhamId = g.Key,
                TenSanPham = g.First().SanPham!.TenSanPham,
                SoLuongBan = g.Sum(x => x.SoLuong),
                DoanhThu = g.Sum(x => (x.DonGia ?? 0) * x.SoLuong)
            })
            .OrderByDescending(x => x.SoLuongBan)
            .Take(10)
            .ToListAsync();

        return Ok(topProducts);
    }
}


