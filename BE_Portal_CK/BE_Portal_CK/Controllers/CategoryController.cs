using BaiCuaMinh.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BE_Portal_CK.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly MyApplicationDbContext _context;

    public CategoriesController(MyApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _context.DanhMucs.ToListAsync();
        return Ok(categories);
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _context.DanhMucs.FindAsync(id);
        if (category == null) return NotFound();
        return Ok(category);
    }

    public class CategoryRequest
    {
        public string TenDanhMuc { get; set; } = string.Empty;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Seller")]
    public async Task<IActionResult> Create([FromBody] CategoryRequest request)
    {
        var category = new DanhMuc
        {
            TenDanhMuc = request.TenDanhMuc
        };
        _context.DanhMucs.Add(category);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Seller")]
    public async Task<IActionResult> Update(int id, [FromBody] CategoryRequest request)
    {
        var category = await _context.DanhMucs.FindAsync(id);
        if (category == null) return NotFound();

        category.TenDanhMuc = request.TenDanhMuc;
        await _context.SaveChangesAsync();
        return Ok(category);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Seller")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _context.DanhMucs.FindAsync(id);
        if (category == null) return NotFound();

        _context.DanhMucs.Remove(category);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}


