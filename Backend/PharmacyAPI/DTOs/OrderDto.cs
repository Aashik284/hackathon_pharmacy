namespace PharmacyAPI.DTOs;

public class CreateOrderDto
{
    public int CustomerId { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? Notes { get; set; }
    public List<OrderItemInputDto> Items { get; set; } = new();
}

public class OrderItemInputDto
{
    public int MedicineId { get; set; }
    public int Quantity { get; set; }
}

public class OrderResponseDto
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string? DeliveryAddress { get; set; }
    public List<OrderItemResponseDto> Items { get; set; } = new();
}

public class OrderItemResponseDto
{
    public string MedicineName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal => Quantity * UnitPrice;
}
