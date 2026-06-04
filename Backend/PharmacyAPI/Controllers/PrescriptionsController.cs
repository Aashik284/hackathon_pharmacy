using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.Models;

namespace PharmacyAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PrescriptionsController : ControllerBase
{
    private readonly PharmacyDbContext   _db;
    private readonly IWebHostEnvironment _env;

    public PrescriptionsController(PharmacyDbContext db, IWebHostEnvironment env)
    {
        _db  = db;
        _env = env;
    }

    // POST: api/prescriptions/upload
    [HttpPost("upload")]
    public async Task<IActionResult> Upload([FromForm] int customerId, IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        // Only JPG, PNG, PDF allowed
        var allowed = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
        var ext     = Path.GetExtension(file.FileName).ToLower();
        if (!allowed.Contains(ext))
            return BadRequest("Only JPG, PNG, or PDF files are allowed.");

        // Max 5MB
        if (file.Length > 5 * 1024 * 1024)
            return BadRequest("File size must be under 5MB.");

        // Save to wwwroot/prescriptions/
        var folder = Path.Combine(_env.WebRootPath, "prescriptions");
        Directory.CreateDirectory(folder);

        var uniqueName = $"{customerId}_{Guid.NewGuid()}{ext}";
        var savePath   = Path.Combine(folder, uniqueName);

        using (var stream = new FileStream(savePath, FileMode.Create))
            await file.CopyToAsync(stream);

        var prescription = new Prescription
        {
            CustomerId = customerId,
            FileName   = file.FileName,
            FilePath   = $"/prescriptions/{uniqueName}",
            IsVerified = false
        };
        _db.Prescriptions.Add(prescription);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            prescriptionId = prescription.PrescriptionId,
            message        = "Prescription uploaded successfully. Awaiting admin verification.",
            filePath       = prescription.FilePath
        });
    }

    // GET: api/prescriptions/customer/1
    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetByCustomer(int customerId)
    {
        var list = await _db.Prescriptions
            .Where(p => p.CustomerId == customerId)
            .OrderByDescending(p => p.UploadedAt)
            .Select(p => new
            {
                p.PrescriptionId,
                p.CustomerId,
                p.FileName,
                p.FilePath,
                p.UploadedAt,
                p.IsVerified,
                p.OrderId
            }).ToListAsync();

        return Ok(list);
    }

    // PUT: api/prescriptions/5/verify  (Admin)
    [HttpPut("{id}/verify")]
    public async Task<IActionResult> Verify(int id)
    {
        var prescription = await _db.Prescriptions.FindAsync(id);
        if (prescription == null) return NotFound();

        prescription.IsVerified = true;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Prescription verified successfully." });
    }
}
