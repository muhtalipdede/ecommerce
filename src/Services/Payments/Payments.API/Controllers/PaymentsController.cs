using Microsoft.AspNetCore.Mvc;
using Payments.Application.DTOs;
using Payments.Application.Services;

namespace Payments.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> CreatePayment([FromBody] CreatePaymentRequest request)
    {
        var payment = await _paymentService.CreatePaymentAsync(request);
        return CreatedAtAction(nameof(GetPaymentById), new { id = payment.Id }, payment);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentResponse>> GetPaymentById(string id)
    {
        var payment = await _paymentService.GetPaymentByIdAsync(id);
        if (payment == null)
        {
            return NotFound();
        }
        return Ok(payment);
    }

    [HttpGet("order/{orderId}")]
    public async Task<ActionResult<PaymentResponse>> GetPaymentByOrderId(string orderId)
    {
        var payment = await _paymentService.GetPaymentByOrderIdAsync(orderId);
        if (payment == null)
        {
            return NotFound();
        }
        return Ok(payment);
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<IEnumerable<PaymentResponse>>> GetPaymentsByCustomerId(string customerId)
    {
        var payments = await _paymentService.GetPaymentsByCustomerIdAsync(customerId);
        return Ok(payments);
    }

    [HttpPost("{id}/process")]
    public async Task<ActionResult<PaymentResponse>> ProcessPayment(string id)
    {
        try
        {
            var payment = await _paymentService.ProcessPaymentAsync(id);
            return Ok(payment);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/refund")]
    public async Task<ActionResult<PaymentResponse>> RefundPayment(string id)
    {
        try
        {
            var payment = await _paymentService.RefundPaymentAsync(id);
            return Ok(payment);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }

    [HttpPost("{id}/fail")]
    public async Task<ActionResult<PaymentResponse>> FailPayment(string id, [FromBody] string reason)
    {
        try
        {
            var payment = await _paymentService.FailPaymentAsync(id, reason);
            return Ok(payment);
        }
        catch (ArgumentException)
        {
            return NotFound();
        }
    }
}