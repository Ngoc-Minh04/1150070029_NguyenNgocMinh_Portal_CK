using System.Security.Claims;
using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public AccountsController(MyApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var users = await _context.TaiKhoans
            .Include(x => x.LoaiTaiKhoan)
            .Select(u => new
            {
                u.Id,
                u.HoTen,
                u.Email,
                u.SoDienThoai,
                u.DiaChi,
                u.TrangThai,
                Role = u.LoaiTaiKhoan!.TenLoai
            })
            .ToListAsync();

        return Ok(users);
    }

    [HttpGet("{id}")]
    [Authorize]
    public async Task<IActionResult> GetById(int id)
    {
        var currentUserId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        if (!isAdmin && currentUserId != id)
        {
            return Forbid();
        }

        var user = await _context.TaiKhoans
            .Include(x => x.LoaiTaiKhoan)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (user == null) return NotFound();

        return Ok(new
        {
            user.Id,
            user.HoTen,
            user.Email,
            user.SoDienThoai,
            user.DiaChi,
            user.AnhDaiDien,
            user.TrangThai,
            Role = user.LoaiTaiKhoan?.TenLoai
        });
    }

    public class UpdateAccountRequest
    {
        public string? HoTen { get; set; }
        public string? SoDienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? AnhDaiDien { get; set; }
        public string? MatKhauHienTai { get; set; }
        public string? MatKhauMoi { get; set; }
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateAccountRequest request)
    {
        var currentUserId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        if (!isAdmin && currentUserId != id)
        {
            return Forbid();
        }

        var user = await _context.TaiKhoans.FindAsync(id);
        if (user == null) return NotFound();

        user.HoTen = request.HoTen ?? user.HoTen;
        user.SoDienThoai = request.SoDienThoai ?? user.SoDienThoai;
        user.DiaChi = request.DiaChi ?? user.DiaChi;
        user.AnhDaiDien = request.AnhDaiDien ?? user.AnhDaiDien;

        if (!string.IsNullOrWhiteSpace(request.MatKhauMoi))
        {
            if (!isAdmin)
            {
                if (string.IsNullOrWhiteSpace(request.MatKhauHienTai) ||
                    !BCrypt.Net.BCrypt.Verify(request.MatKhauHienTai, user.MatKhau))
                {
                    return BadRequest(new { message = "Mật khẩu hiện tại không đúng" });
                }
            }

            user.MatKhau = BCrypt.Net.BCrypt.HashPassword(request.MatKhauMoi);
        }

        await _context.SaveChangesAsync();
        return Ok(new { message = "Cập nhật tài khoản thành công" });
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> LockAccount(int id)
    {
        var user = await _context.TaiKhoans.FindAsync(id);
        if (user == null) return NotFound();

        user.TrangThai = false;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đã khóa tài khoản" });
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : 0;
    }
}


