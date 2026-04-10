using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Api.Data;
using OrderService.Api.Models;
using OrderService.Api.DTOs;
using System.Text.Json;
using OrderService.Api.Services.Messaging;

namespace OrderService.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly OrdersDbContext _context;
    private readonly ICustomerClient _customerClient;
    private readonly IProductClient _productClient;
    private readonly RabbitMQPublisher _publisher;

    public OrdersController(
        OrdersDbContext context,
        ICustomerClient customerClient,
        IProductClient productClient)
    {
        _context = context;
        _customerClient = customerClient;
        _productClient = productClient;

        _publisher = new RabbitMQPublisher("rabbitmq", "orders-queue");
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _context.Orders
            .Select(order => MapToResponse(order))
            .ToListAsync();

        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
            return NotFound();

        return Ok(MapToResponse(order));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var customerExists = await _customerClient
            .CustomerExistsAsync(request.CustomerReferenceId);

        if (!customerExists)
            return BadRequest("Customer does not exist.");

        var productExists = await _productClient
            .ProductExistsAsync(request.ProductReferenceId);

        if (!productExists)
            return BadRequest("Product does not exist.");

        var order = new Order
        {
            Total = request.OrderTotalAmount,
            CustomerId = request.CustomerReferenceId,
            ProductId = request.ProductReferenceId,
            Quantity = request.ProductQuantity,
            Status = request.CurrentOrderStatus
        };

        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();

        var message = JsonSerializer.Serialize(new
        {
            order.Id,
            order.Total,
            order.CustomerId,
            order.ProductId,
            order.Quantity,
            order.Status,
            order.CreatedAt
        });

        _publisher.Publish(message);

        return CreatedAtAction(
            nameof(GetById),
            new { id = order.Id },
            MapToResponse(order)
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingOrder = await _context.Orders.FindAsync(id);

        if (existingOrder == null)
            return NotFound();

        var customerExists = await _customerClient
            .CustomerExistsAsync(request.CustomerReferenceId);

        if (!customerExists)
            return BadRequest("Customer does not exist.");

        var productExists = await _productClient
            .ProductExistsAsync(request.ProductReferenceId);

        if (!productExists)
            return BadRequest("Product does not exist.");

        existingOrder.Total = request.OrderTotalAmount;
        existingOrder.CustomerId = request.CustomerReferenceId;
        existingOrder.ProductId = request.ProductReferenceId;
        existingOrder.Quantity = request.ProductQuantity;
        existingOrder.Status = request.CurrentOrderStatus;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
            return NotFound();

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static OrderResponse MapToResponse(Order order)
    {
        return new OrderResponse
        {
            OrderReferenceNumber = order.Id,
            OrderTotalAmount = order.Total,
            CustomerReferenceId = order.CustomerId,
            ProductReferenceId = order.ProductId,
            ProductQuantity = order.Quantity,
            CurrentOrderStatus = order.Status,
            OrderCreatedDate = order.CreatedAt
        };
    }
}