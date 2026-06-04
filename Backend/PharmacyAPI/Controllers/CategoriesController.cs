using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;

namespace PharmacyAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly PharmacyDbContext _db;

    public CategoriesController(PharmacyDbContext db) => _db = db;

    // GET: api/categories
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var categories = await _db.Categories
            .Select(c => new CategoryDto
            {
                CategoryId  = c.CategoryId,
                Name        = c.Name,
                Description = c.Description
            })
            .ToListAsync();

        return Ok(categories);
    }

    // POST: api/categories
    [HttpPost]
    public async Task<IActionResult> Create(CategoryDto dto)
    {
        var category = new Category
        {
            Name        = dto.Name,
            Description = dto.Description
        };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return Ok(category);
    }
}
