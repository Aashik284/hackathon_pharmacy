namespace PharmacyAPI.DTOs;

public class MedicineDto
{
    public int MedicineId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? CategoryName { get; set; }
    public string? Dosage { get; set; }
    public string? Packaging { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool RequiresPrescription { get; set; }
    public string? ImageUrl { get; set; }
}

public class CreateMedicineDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public string? Dosage { get; set; }
    public string? Packaging { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public bool RequiresPrescription { get; set; }
    public string? ImageUrl { get; set; }
}
