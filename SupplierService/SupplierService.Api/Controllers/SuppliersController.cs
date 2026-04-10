using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplierService.Api.Data;
using SupplierService.Api.DTOs;
using SupplierService.Api.Models;

namespace SupplierService.Api.Controllers;

[ApiController]
[Route("api/suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly SuppliersDbContext _context;

    public SuppliersController(SuppliersDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var suppliers = await _context.Suppliers
            .AsNoTracking()
            .ToListAsync();

        var response = suppliers.Select(MapToResponse);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);

        if (supplier == null)
            return NotFound();

        return Ok(MapToResponse(supplier));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var supplier = new Supplier
        {
            Name = request.SupplierCompanyName,
            Email = request.SupplierEmailAddress,
            Phone = request.SupplierPhoneNumber,
            Address = request.SupplierBusinessAddress
        };

        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = supplier.Id },
            MapToResponse(supplier));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateSupplierRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingSupplier = await _context.Suppliers.FindAsync(id);

        if (existingSupplier == null)
            return NotFound();

        existingSupplier.Name = request.SupplierCompanyName;
        existingSupplier.Email = request.SupplierEmailAddress;
        existingSupplier.Phone = request.SupplierPhoneNumber;
        existingSupplier.Address = request.SupplierBusinessAddress;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);

        if (supplier == null)
            return NotFound();

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static SupplierResponse MapToResponse(Supplier supplier)
    {
        return new SupplierResponse
        {
            SupplierReferenceNumber = supplier.Id,
            SupplierCompanyName = supplier.Name,
            SupplierEmailAddress = supplier.Email,
            SupplierPhoneNumber = supplier.Phone,
            SupplierBusinessAddress = supplier.Address,
            SupplierCreatedDate = supplier.CreatedAt
        };
    }
}