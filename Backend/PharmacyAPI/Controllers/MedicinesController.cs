using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;

namespace PharmacyAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly PharmacyDbContext _db;

    public MedicinesController(PharmacyDbContext db) => _db = db;

    // GET: api/medicines?categoryId=1&search=para
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? categoryId,
        [FromQuery] string? search)
    {
        var query = _db.Medicines
            .Include(m => m.Category)
            .Where(m => m.IsActive)
            .AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(m => m.CategoryId == categoryId);

        if (!string.IsNullOrEmpty(search))
            query = query.Where(m => m.Name.Contains(search));

        var result = await query.Select(m => new MedicineDto
        {
            MedicineId           = m.MedicineId,
            Name                 = m.Name,
            Description          = m.Description,
            CategoryName         = m.Category!.Name,
            Dosage               = m.Dosage,
            Packaging            = m.Packaging,
            Price                = m.Price,
            StockQuantity        = m.StockQuantity,
            RequiresPrescription = m.RequiresPrescription,
            ImageUrl             = m.ImageUrl
        }).ToListAsync();

        return Ok(result);
    }

    // GET: api/medicines/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var m = await _db.Medicines
            .Include(m => m.Category)
            .FirstOrDefaultAsync(m => m.MedicineId == id);

        if (m == null) return NotFound();

        return Ok(new MedicineDto
        {
            MedicineId           = m.MedicineId,
            Name                 = m.Name,
            Description          = m.Description,
            CategoryName         = m.Category?.Name,
            Dosage               = m.Dosage,
            Packaging            = m.Packaging,
            Price                = m.Price,
            StockQuantity        = m.StockQuantity,
            RequiresPrescription = m.RequiresPrescription,
            ImageUrl             = m.ImageUrl
        });
    }

    // POST: api/medicines  (Admin)
    [HttpPost]
    public async Task<IActionResult> Create(CreateMedicineDto dto)
    {
        var medicine = new Medicine
        {
            Name                 = dto.Name,
            Description          = dto.Description,
            CategoryId           = dto.CategoryId,
            Dosage               = dto.Dosage,
            Packaging            = dto.Packaging,
            Price                = dto.Price,
            StockQuantity        = dto.StockQuantity,
            RequiresPrescription = dto.RequiresPrescription,
            ImageUrl             = dto.ImageUrl
        };
        _db.Medicines.Add(medicine);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = medicine.MedicineId }, medicine);
    }

    // PUT: api/medicines/5/stock  (Admin — update stock quantity)
    [HttpPut("{id}/stock")]
    public async Task<IActionResult> UpdateStock(int id, [FromBody] int quantity)
    {
        var medicine = await _db.Medicines.FindAsync(id);
        if (medicine == null) return NotFound();

        medicine.StockQuantity = quantity;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Stock updated", newQuantity = quantity });
    }

    // DELETE: api/medicines/5  (Admin — soft delete)
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var medicine = await _db.Medicines.FindAsync(id);
        if (medicine == null) return NotFound();

        medicine.IsActive = false;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Medicine removed from catalogue" });
    }
}
