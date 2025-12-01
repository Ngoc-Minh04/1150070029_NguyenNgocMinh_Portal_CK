using System.Security.Claims;
using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewsController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public ReviewsController(MyApplicationDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : 0;
    }

    [HttpGet("product/{sanPhamId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByProduct(int sanPhamId)
    {
        var reviews = await _context.DanhGia
            .Include(r => r.TaiKhoan)
            .Where(r => r.SanPhamId == sanPhamId)
            .OrderByDescending(r => r.NgayDanhGia)
            .Select(r => new
            {
                r.Id,
                r.SanPhamId,
                r.TaiKhoanId,
                r.NoiDung,
                r.Diem,
                r.NgayDanhGia,
                TenNguoiDung = r.TaiKhoan!.HoTen
            })
            .ToListAsync();

        return Ok(reviews);
    }

    public class CreateReviewRequest
    {
        public int SanPhamId { get; set; }
        public string? NoiDung { get; set; }
        public int Diem { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest request)
    {
        var userId = GetCurrentUserId();

        // Chỉ cho phép user đã mua sản phẩm
        var hasBought = await _context.DonHangs
            .Include(o => o.ChiTietDonHangs)
            .AnyAsync(o => o.TaiKhoanId == userId &&
                           o.TrangThai != "Hủy" &&
                           o.ChiTietDonHangs.Any(d => d.SanPhamId == request.SanPhamId));

        if (!hasBought)
        {
            return BadRequest(new { message = "Bạn phải mua sản phẩm này mới được đánh giá" });
        }

        var review = new DanhGium
        {
            SanPhamId = request.SanPhamId,
            TaiKhoanId = userId,
            NoiDung = request.NoiDung,
            Diem = request.Diem,
            NgayDanhGia = DateTime.Now
        };

        _context.DanhGia.Add(review);
        await _context.SaveChangesAsync();

        return Ok(review);
    }

    public class UpdateReviewRequest
    {
        public string? NoiDung { get; set; }
        public int? Diem { get; set; }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateReviewRequest request)
    {
        var userId = GetCurrentUserId();
        var review = await _context.DanhGia.FindAsync(id);
        if (review == null) return NotFound();

        if (review.TaiKhoanId != userId)
        {
            return Forbid();
        }

        if (request.NoiDung != null)
        {
            review.NoiDung = request.NoiDung;
        }

        if (request.Diem.HasValue)
        {
            review.Diem = request.Diem.Value;
        }

        await _context.SaveChangesAsync();
        return Ok(review);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        var review = await _context.DanhGia.FindAsync(id);
        if (review == null) return NotFound();

        if (!isAdmin && review.TaiKhoanId != userId)
        {
            return Forbid();
        }

        _context.DanhGia.Remove(review);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}


