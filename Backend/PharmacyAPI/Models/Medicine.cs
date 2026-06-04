namespace PharmacyAPI.Models;

public class Medicine
{
    public int MedicineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public string? Dosage { get; set; }
    public string? Packaging { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool RequiresPrescription { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    // Navigation
    public Category? Category { get; set; }
}
