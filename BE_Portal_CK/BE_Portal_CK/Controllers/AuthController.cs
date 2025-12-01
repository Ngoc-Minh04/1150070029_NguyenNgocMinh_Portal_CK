using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly MyApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AuthController(MyApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public class RegisterRequest
    {
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
    }

    public class AuthResponse
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime Expiration { get; set; }
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (await _context.TaiKhoans.AnyAsync(x => x.Email == request.Email))
        {
            return BadRequest(new { message = "Email đã tồn tại" });
        }

        var customerRole = await _context.LoaiTaiKhoans.FirstOrDefaultAsync(x => x.TenLoai == "Customer");
        var taiKhoan = new TaiKhoan
        {
            HoTen = request.HoTen,
            Email = request.Email,
            // Demo: hash rất đơn giản, thực tế nên dùng BCrypt
            MatKhau = BCrypt.Net.BCrypt.HashPassword(request.MatKhau),
            LoaiTaiKhoanId = customerRole?.Id,
            TrangThai = true
        };

        _context.TaiKhoans.Add(taiKhoan);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Đăng ký thành công" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var user = await _context.TaiKhoans
            .Include(x => x.LoaiTaiKhoan)
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.MatKhau, user.MatKhau))
        {
            return Unauthorized(new { message = "Email hoặc mật khẩu không đúng" });
        }

        if (user.TrangThai == false)
        {
            return Unauthorized(new { message = "Tài khoản đã bị khóa" });
        }

        var (token, expiration) = GenerateJwtToken(user);

        // Demo: refresh token là 1 GUID đơn giản, không lưu DB để giảm phức tạp
        var refreshToken = Guid.NewGuid().ToString("N");

        return Ok(new AuthResponse
        {
            Token = token,
            RefreshToken = refreshToken,
            Expiration = expiration
        });
    }

    [HttpPost("refresh-token")]
    public IActionResult RefreshToken([FromBody] string refreshToken)
    {
        // Demo: luôn cho phép refresh nếu gửi lên bất kỳ chuỗi nào
        // Thực tế: cần lưu refreshToken và kiểm tra hạn, trạng thái...
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            return BadRequest(new { message = "Refresh token không hợp lệ" });
        }

        // Vì không link được với user cụ thể, chỉ trả về lỗi để đơn giản.
        return BadRequest(new { message = "Chức năng refresh token demo, vui lòng đăng nhập lại." });
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        // Với JWT stateless, logout phía server chỉ là cho FE xóa token.
        return Ok(new { message = "Đăng xuất thành công" });
    }

    [HttpGet("me")]
    public async Task<IActionResult> Me()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Unauthorized();
        }

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var user = await _context.TaiKhoans
            .Include(x => x.LoaiTaiKhoan)
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user == null)
        {
            return NotFound();
        }

        return Ok(new
        {
            user.Id,
            user.HoTen,
            user.Email,
            user.SoDienThoai,
            user.DiaChi,
            user.AnhDaiDien,
            Role = user.LoaiTaiKhoan?.TenLoai
        });
    }

    private (string token, DateTime expiration) GenerateJwtToken(TaiKhoan user)
    {
        var jwtKey = _configuration["Jwt:Key"] ?? "THIS_IS_DEMO_SECRET_KEY_CHANGE_IT";
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "DemoIssuer";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "DemoAudience";
        var keyBytes = Encoding.UTF8.GetBytes(jwtKey);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Email),
        };

        if (!string.IsNullOrEmpty(user.LoaiTaiKhoan?.TenLoai))
        {
            claims.Add(new Claim(ClaimTypes.Role, user.LoaiTaiKhoan.TenLoai));
        }

        var tokenHandler = new JwtSecurityTokenHandler();
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(2),
            Issuer = jwtIssuer,
            Audience = jwtAudience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return (tokenHandler.WriteToken(token), tokenDescriptor.Expires ?? DateTime.UtcNow.AddHours(2));
    }
}


