using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyAPI.Data;
using PharmacyAPI.DTOs;
using PharmacyAPI.Models;

namespace PharmacyAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController : ControllerBase
{
    private readonly PharmacyDbContext _db;

    public CustomersController(PharmacyDbContext db) => _db = db;

    // GET: api/customers
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var customers = await _db.Customers
            .Select(c => new CustomerDto
            {
                CustomerId = c.CustomerId,
                FullName   = c.FullName,
                Email      = c.Email,
                Phone      = c.Phone,
                Address    = c.Address
            }).ToListAsync();

        return Ok(customers);
    }

    // GET: api/customers/1
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var c = await _db.Customers.FindAsync(id);
        if (c == null) return NotFound();

        return Ok(new CustomerDto
        {
            CustomerId = c.CustomerId,
            FullName   = c.FullName,
            Email      = c.Email,
            Phone      = c.Phone,
            Address    = c.Address
        });
    }

    // POST: api/customers
    [HttpPost]
    public async Task<IActionResult> Create(CreateCustomerDto dto)
    {
        // Prevent duplicate email
        if (await _db.Customers.AnyAsync(c => c.Email == dto.Email))
            return BadRequest("Email already registered.");

        var customer = new Customer
        {
            FullName = dto.FullName,
            Email    = dto.Email,
            Phone    = dto.Phone,
            Address  = dto.Address
        };
        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();
        return Ok(customer);
    }

    // PUT: api/customers/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateCustomerDto dto)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer == null) return NotFound();

        customer.FullName = dto.FullName;
        customer.Phone    = dto.Phone;
        customer.Address  = dto.Address;
        await _db.SaveChangesAsync();
        return Ok(customer);
    }
}
