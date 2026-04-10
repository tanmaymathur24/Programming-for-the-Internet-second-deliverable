using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductService.Api.Data;
using ProductService.Api.DTOs;
using ProductService.Api.Models;

namespace ProductService.Api.Controllers;

[ApiController]
[Route("api/Products")]
public class ProductsController : ControllerBase
{
    private readonly ProductDbContext _context;
    private readonly ISupplierClient _supplierClient;

    public ProductsController(
        ProductDbContext context,
        ISupplierClient supplierClient)
    {
        _context = context;
        _supplierClient = supplierClient;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products.ToListAsync();

        var response = products.Select(MapToResponse);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        return Ok(MapToResponse(product));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var supplierExists = await _supplierClient
            .SupplierExistsAsync(request.SupplierReferenceId);

        if (!supplierExists)
            return BadRequest("Supplier does not exist.");

        var product = new Product
        {
            Name = request.ProductTitle,
            Description = request.ProductDetails,
            Price = request.ProductUnitPrice,
            Stock = request.AvailableStockQuantity,
            SupplierId = request.SupplierReferenceId
        };

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            MapToResponse(product));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingProduct = await _context.Products.FindAsync(id);

        if (existingProduct == null)
            return NotFound();

        var supplierExists = await _supplierClient
            .SupplierExistsAsync(request.SupplierReferenceId);

        if (!supplierExists)
            return BadRequest("Supplier does not exist.");

        existingProduct.Name = request.ProductTitle;
        existingProduct.Description = request.ProductDetails;
        existingProduct.Price = request.ProductUnitPrice;
        existingProduct.Stock = request.AvailableStockQuantity;
        existingProduct.SupplierId = request.SupplierReferenceId;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static ProductResponse MapToResponse(Product product)
    {
        return new ProductResponse
        {
            ProductReferenceNumber = product.Id,
            ProductTitle = product.Name,
            ProductDetails = product.Description,
            ProductUnitPrice = product.Price,
            AvailableStockQuantity = product.Stock,
            SupplierReferenceId = product.SupplierId,
            ProductCreatedDate = product.CreatedAt
        };
    }
}