using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentService.Api.Data;
using PaymentService.Api.DTOs;
using PaymentService.Api.Models;

namespace PaymentService.Api.Controllers;

[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentsDbContext _context;
    private readonly IOrderClient _orderClient;

    public PaymentsController(
        PaymentsDbContext context,
        IOrderClient orderClient)
    {
        _context = context;
        _orderClient = orderClient;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var payments = await _context.Payments.ToListAsync();

        var response = payments.Select(MapToResponse);

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var payment = await _context.Payments.FindAsync(id);

        if (payment == null)
            return NotFound();

        return Ok(MapToResponse(payment));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePaymentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var orderExists = await _orderClient
            .OrderExistsAsync(request.OrderReferenceId);

        if (!orderExists)
            return BadRequest("Order does not exist.");

        var payment = new Payment
        {
            OrderId = request.OrderReferenceId,
            Amount = request.PaymentAmount,
            PaymentMethod = request.SelectedPaymentMethod,
            Status = request.CurrentPaymentStatus
        };

        await _context.Payments.AddAsync(payment);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = payment.Id },
            MapToResponse(payment));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePaymentRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingPayment = await _context.Payments.FindAsync(id);

        if (existingPayment == null)
            return NotFound();

        var orderExists = await _orderClient
            .OrderExistsAsync(request.OrderReferenceId);

        if (!orderExists)
            return BadRequest("Order does not exist.");

        existingPayment.OrderId = request.OrderReferenceId;
        existingPayment.Amount = request.PaymentAmount;
        existingPayment.PaymentMethod = request.SelectedPaymentMethod;
        existingPayment.Status = request.CurrentPaymentStatus;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var payment = await _context.Payments.FindAsync(id);

        if (payment == null)
            return NotFound();

        _context.Payments.Remove(payment);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static PaymentResponse MapToResponse(Payment payment)
    {
        return new PaymentResponse
        {
            PaymentReferenceNumber = payment.Id,
            OrderReferenceId = payment.OrderId,
            PaymentAmount = payment.Amount,
            SelectedPaymentMethod = payment.PaymentMethod,
            CurrentPaymentStatus = payment.Status,
            PaymentCreatedDate = payment.CreatedAt
        };
    }
}