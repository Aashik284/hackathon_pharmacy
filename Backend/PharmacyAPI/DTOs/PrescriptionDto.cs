namespace PharmacyAPI.DTOs;

public class PrescriptionDto
{
    public int PrescriptionId { get; set; }
    public int CustomerId { get; set; }
    public int? OrderId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public DateTime UploadedAt { get; set; }
    public bool IsVerified { get; set; }
}
