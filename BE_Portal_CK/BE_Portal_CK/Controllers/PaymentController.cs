using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PaymentsController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public PaymentsController(MyApplicationDbContext context)
    {
        _context = context;
    }

    public class CreatePaymentRequest
    {
        public int DonHangId { get; set; }
        public string PhuongThuc { get; set; } = "COD"; // COD hoặc ChuyenKhoan
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request)
    {
        var order = await _context.DonHangs.FirstOrDefaultAsync(o => o.Id == request.DonHangId);
        if (order == null) return NotFound(new { message = "Không tìm thấy đơn hàng" });

        var payment = new ThanhToan
        {
            DonHangId = order.Id,
            PhuongThuc = request.PhuongThuc,
            SoTien = order.TongTien,
            // TrangThai & NgayThanhToan có default trong DB
        };

        _context.ThanhToans.Add(payment);
        await _context.SaveChangesAsync();

        return Ok(payment);
    }

    [HttpPost("vnpay/callback")]
    [AllowAnonymous]
    public IActionResult VnPayCallback()
    {
        // Demo: không tích hợp thật, chỉ trả về OK.
        return Ok(new { message = "VNPay callback demo" });
    }

    [HttpPut("{id}/confirm")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Confirm(int id)
    {
        var payment = await _context.ThanhToans.FindAsync(id);
        if (payment == null) return NotFound();

        payment.TrangThai = "Đã thanh toán";
        payment.NgayThanhToan = DateTime.Now;

        await _context.SaveChangesAsync();

        return Ok(payment);
    }
}


