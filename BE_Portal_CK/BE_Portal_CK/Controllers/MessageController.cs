using System.Security.Claims;
using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public MessagesController(MyApplicationDbContext context)
    {
        _context = context;
    }

    private int GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(userIdClaim, out var id) ? id : 0;
    }

    [HttpGet("{receiverId}")]
    public async Task<IActionResult> GetConversation(int receiverId)
    {
        var userId = GetCurrentUserId();

        var messages = await _context.TinNhans
            .Where(m =>
                (m.NguoiGuiId == userId && m.NguoiNhanId == receiverId) ||
                (m.NguoiGuiId == receiverId && m.NguoiNhanId == userId))
            .OrderBy(m => m.ThoiGian)
            .ToListAsync();

        return Ok(messages);
    }

    public class SendMessageRequest
    {
        public int NguoiNhanId { get; set; }
        public string NoiDung { get; set; } = string.Empty;
    }

    [HttpPost]
    public async Task<IActionResult> Send([FromBody] SendMessageRequest request)
    {
        var userId = GetCurrentUserId();

        var message = new TinNhan
        {
            NguoiGuiId = userId,
            NguoiNhanId = request.NguoiNhanId,
            NoiDung = request.NoiDung,
            ThoiGian = DateTime.Now
        };

        _context.TinNhans.Add(message);
        await _context.SaveChangesAsync();

        return Ok(message);
    }

    [HttpGet("conversations")]
    public async Task<IActionResult> GetConversations()
    {
        var userId = GetCurrentUserId();

        var conversations = await _context.TinNhans
            .Where(m => m.NguoiGuiId == userId || m.NguoiNhanId == userId)
            .GroupBy(m => m.NguoiGuiId == userId ? m.NguoiNhanId : m.NguoiGuiId)
            .Select(g => new
            {
                UserId = g.Key,
                LastMessage = g.OrderByDescending(m => m.ThoiGian).FirstOrDefault()!
            })
            .ToListAsync();

        return Ok(conversations);
    }
}


