using System.Security.Claims;
using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public OrdersController(MyApplicationDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : 0;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders()
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        var query = _context.DonHangs
            .Include(o => o.ChiTietDonHangs)
            .ThenInclude(ct => ct.SanPham)
            .AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(o => o.TaiKhoanId == userId);
        }

        var orders = await query
            .OrderByDescending(o => o.NgayDat)
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        var order = await _context.DonHangs
            .Include(o => o.ChiTietDonHangs)
            .ThenInclude(ct => ct.SanPham)
            .FirstOrDefaultAsync(o => o.Id == id);

        if (order == null) return NotFound();

        if (!isAdmin && order.TaiKhoanId != userId)
        {
            return Forbid();
        }

        return Ok(order);
    }

    [HttpPost]
    public async Task<IActionResult> CreateFromCart()
    {
        var userId = GetCurrentUserId();

        var cart = await _context.GioHangs
            .Include(c => c.ChiTietGioHangs)
            .ThenInclude(ct => ct.SanPham)
            .FirstOrDefaultAsync(c => c.TaiKhoanId == userId);

        if (cart == null || !cart.ChiTietGioHangs.Any())
        {
            return BadRequest(new { message = "Giỏ hàng trống" });
        }

        var order = new DonHang
        {
            TaiKhoanId = userId,
            NgayDat = DateTime.Now,
            TrangThai = "Chờ xử lý"
        };

        decimal total = 0;
        foreach (var item in cart.ChiTietGioHangs)
        {
            if (item.SanPham == null) continue;

            var detail = new ChiTietDonHang
            {
                SanPhamId = item.SanPhamId,
                SoLuong = item.SoLuong,
                DonGia = item.SanPham.Gia
            };
            order.ChiTietDonHangs.Add(detail);
            total += item.SoLuong * item.SanPham.Gia;
        }

        order.TongTien = total;

        _context.DonHangs.Add(order);

        // Xóa giỏ hàng sau khi tạo đơn
        _context.ChiTietGioHangs.RemoveRange(cart.ChiTietGioHangs);
        cart.NgayCapNhat = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(order);
    }

    public class UpdateStatusRequest
    {
        public string TrangThai { get; set; } = string.Empty;
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusRequest request)
    {
        var order = await _context.DonHangs.FindAsync(id);
        if (order == null) return NotFound();

        order.TrangThai = request.TrangThai;
        await _context.SaveChangesAsync();

        return Ok(order);
    }
}


