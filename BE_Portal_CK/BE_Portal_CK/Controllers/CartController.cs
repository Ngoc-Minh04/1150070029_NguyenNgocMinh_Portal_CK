using System.Security.Claims;
using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public CartController(MyApplicationDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : 0;
    }

    private async Task<GioHang> GetOrCreateCartAsync(int userId)
    {
        var cart = await _context.GioHangs
            .Include(c => c.ChiTietGioHangs)
            .FirstOrDefaultAsync(c => c.TaiKhoanId == userId);

        if (cart == null)
        {
            cart = new GioHang
            {
                TaiKhoanId = userId,
                NgayCapNhat = DateTime.Now,
                ChiTietGioHangs = new List<ChiTietGioHang>()
            };
            _context.GioHangs.Add(cart);
            await _context.SaveChangesAsync();
        }

        return cart;
    }

    [HttpGet]
    public async Task<IActionResult> GetCart()
    {
        var userId = GetCurrentUserId();
        var cart = await _context.GioHangs
            .Include(c => c.ChiTietGioHangs)
            .ThenInclude(ct => ct.SanPham)
            .FirstOrDefaultAsync(c => c.TaiKhoanId == userId);

        if (cart == null)
        {
            return Ok(new { items = Array.Empty<object>(), total = 0m });
        }

        var items = cart.ChiTietGioHangs.Select(ct => new
        {
            ct.SanPhamId,
            ct.SanPham!.TenSanPham,
            ct.SanPham.Gia,
            ct.SoLuong,
            ThanhTien = ct.SoLuong * ct.SanPham.Gia
        }).ToList();

        var total = items.Sum(i => i.ThanhTien);
        return Ok(new { items, total });
    }

    public class CartItemRequest
    {
        public int SanPhamId { get; set; }
        public int SoLuong { get; set; }
    }

    [HttpPost("add")]
    public async Task<IActionResult> Add([FromBody] CartItemRequest request)
    {
        var userId = GetCurrentUserId();
        var cart = await GetOrCreateCartAsync(userId);

        var item = cart.ChiTietGioHangs.FirstOrDefault(x => x.SanPhamId == request.SanPhamId);
        if (item == null)
        {
            item = new ChiTietGioHang
            {
                SanPhamId = request.SanPhamId,
                SoLuong = request.SoLuong,
                GioHangId = cart.Id
            };
            cart.ChiTietGioHangs.Add(item);
        }
        else
        {
            item.SoLuong += request.SoLuong;
        }

        cart.NgayCapNhat = DateTime.Now;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đã thêm vào giỏ hàng" });
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] CartItemRequest request)
    {
        var userId = GetCurrentUserId();
        var cart = await GetOrCreateCartAsync(userId);

        var item = cart.ChiTietGioHangs.FirstOrDefault(x => x.SanPhamId == request.SanPhamId);
        if (item == null) return NotFound();

        item.SoLuong = request.SoLuong;
        if (item.SoLuong <= 0)
        {
            _context.ChiTietGioHangs.Remove(item);
        }

        cart.NgayCapNhat = DateTime.Now;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đã cập nhật giỏ hàng" });
    }

    [HttpDelete("remove/{sanPhamId}")]
    public async Task<IActionResult> Remove(int sanPhamId)
    {
        var userId = GetCurrentUserId();
        var cart = await GetOrCreateCartAsync(userId);

        var item = cart.ChiTietGioHangs.FirstOrDefault(x => x.SanPhamId == sanPhamId);
        if (item == null) return NotFound();

        _context.ChiTietGioHangs.Remove(item);
        cart.NgayCapNhat = DateTime.Now;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đã xóa sản phẩm khỏi giỏ hàng" });
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear()
    {
        var userId = GetCurrentUserId();
        var cart = await _context.GioHangs
            .Include(c => c.ChiTietGioHangs)
            .FirstOrDefaultAsync(c => c.TaiKhoanId == userId);

        if (cart == null) return Ok();

        _context.ChiTietGioHangs.RemoveRange(cart.ChiTietGioHangs);
        cart.NgayCapNhat = DateTime.Now;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đã xóa toàn bộ giỏ hàng" });
    }
}


