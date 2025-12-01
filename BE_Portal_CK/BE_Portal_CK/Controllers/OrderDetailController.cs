using System.Security.Claims;
using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/orders/{orderId}/details")]
[Authorize]
public class OrderDetailController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public OrderDetailController(MyApplicationDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : 0;
    }

    [HttpGet]
    public async Task<IActionResult> GetDetails(int orderId)
    {
        var userId = GetCurrentUserId();
        var isAdmin = User.IsInRole("Admin");

        var order = await _context.DonHangs.FirstOrDefaultAsync(o => o.Id == orderId);
        if (order == null) return NotFound();

        if (!isAdmin && order.TaiKhoanId != userId)
        {
            return Forbid();
        }

        var details = await _context.ChiTietDonHangs
            .Include(d => d.SanPham)
            .Where(d => d.DonHangId == orderId)
            .ToListAsync();

        return Ok(details);
    }
}


