namespace PharmacyAPI.Models;

public class Prescription
{
    public int PrescriptionId { get; set; }
    public int CustomerId { get; set; }
    public int? OrderId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; } = DateTime.Now;
    public bool IsVerified { get; set; } = false;

    // Navigation
    public Customer? Customer { get; set; }
    public Order? Order { get; set; }
}
