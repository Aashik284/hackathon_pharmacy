using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;

namespace PharmacyAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly PharmacyDbContext _db;

    public OrdersController(PharmacyDbContext db) => _db = db;

    // POST: api/orders  — Place a new order
    [HttpPost]
    public async Task<IActionResult> PlaceOrder(CreateOrderDto dto)
    {
        if (!dto.Items.Any())
            return BadRequest("Order must have at least one item.");

        // Load medicines
        var medicineIds = dto.Items.Select(i => i.MedicineId).ToList();
        var medicines   = await _db.Medicines
            .Where(m => medicineIds.Contains(m.MedicineId) && m.IsActive)
            .ToListAsync();

        if (medicines.Count != medicineIds.Count)
            return BadRequest("One or more medicines not found.");

        // Check if any item requires a prescription
        var prescriptionMeds = medicines.Where(m => m.RequiresPrescription).ToList();
        if (prescriptionMeds.Any())
        {
            var hasVerifiedRx = await _db.Prescriptions
                .AnyAsync(p => p.CustomerId == dto.CustomerId
                            && p.IsVerified
                            && p.OrderId == null);

            if (!hasVerifiedRx)
                return BadRequest(new
                {
                    message              = "Prescription required. Please upload and get your prescription verified first.",
                    requiresPrescription = true,
                    medicines            = prescriptionMeds.Select(m => m.Name)
                });
        }

        // Check stock for all items
        foreach (var item in dto.Items)
        {
            var med = medicines.First(m => m.MedicineId == item.MedicineId);
            if (med.StockQuantity < item.Quantity)
                return BadRequest($"Insufficient stock for '{med.Name}'. Available: {med.StockQuantity}");
        }

        // Create the order
        var order = new Order
        {
            CustomerId      = dto.CustomerId,
            DeliveryAddress = dto.DeliveryAddress,
            Notes           = dto.Notes,
            Status          = "Confirmed",
            TotalAmount     = 0
        };
        _db.Orders.Add(order);
        await _db.SaveChangesAsync();

        // Add order items + auto-deduct inventory
        decimal total = 0;
        foreach (var item in dto.Items)
        {
            var med = medicines.First(m => m.MedicineId == item.MedicineId);

            _db.OrderItems.Add(new OrderItem
            {
                OrderId    = order.OrderId,
                MedicineId = item.MedicineId,
                Quantity   = item.Quantity,
                UnitPrice  = med.Price
            });

            med.StockQuantity -= item.Quantity;   // Auto inventory update
            total             += med.Price * item.Quantity;
        }

        order.TotalAmount = total;

        // Link verified prescription to this order
        if (prescriptionMeds.Any())
        {
            var rx = await _db.Prescriptions
                .FirstOrDefaultAsync(p => p.CustomerId == dto.CustomerId
                                       && p.IsVerified
                                       && p.OrderId == null);
            if (rx != null) rx.OrderId = order.OrderId;
        }

        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = order.OrderId },
            new { orderId = order.OrderId, totalAmount = total, status = order.Status });
    }

    // GET: api/orders/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Medicine)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null) return NotFound();

        return Ok(MapToResponse(order));
    }

    // GET: api/orders/customer/1  — Order history
    [HttpGet("customer/{customerId}")]
    public async Task<IActionResult> GetByCustomer(int customerId)
    {
        var orders = await _db.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Medicine)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();

        return Ok(orders.Select(MapToResponse));
    }

    // PUT: api/orders/5/status  — Admin update status
    [HttpPut("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
    {
        var valid = new[] { "Pending", "Confirmed", "Dispatched", "Delivered", "Cancelled" };
        if (!valid.Contains(status))
            return BadRequest("Invalid status value.");

        var order = await _db.Orders.FindAsync(id);
        if (order == null) return NotFound();

        order.Status = status;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Status updated", status });
    }

    // ── Helper ───────────────────────────────────────────────
    private static OrderResponseDto MapToResponse(Order o) => new()
    {
        OrderId         = o.OrderId,
        CustomerName    = o.Customer?.FullName ?? "",
        OrderDate       = o.OrderDate,
        Status          = o.Status,
        TotalAmount     = o.TotalAmount,
        DeliveryAddress = o.DeliveryAddress,
        Items = o.OrderItems.Select(oi => new OrderItemResponseDto
        {
            MedicineName = oi.Medicine?.Name ?? "",
            Quantity     = oi.Quantity,
            UnitPrice    = oi.UnitPrice
        }).ToList()
    };
}
