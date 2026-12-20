using Microsoft.AspNetCore.Mvc;

using PaymentGateway.Api.Models.Requests;
using PaymentGateway.Api.Models.Responses;
using PaymentGateway.Api.Services;

namespace PaymentGateway.Api.Controllers;

[ApiController]
[Route("api/payments")]
public sealed class PaymentsController(IPaymentsService paymentsService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<PostPaymentResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<PostPaymentResponse>> ProcessPaymentAsync(
        [FromBody] PostPaymentRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var payment = await paymentsService.ProcessAsync(request, cancellationToken);
            return CreatedAtAction(
                nameof(GetPaymentAsync),
                new { id = payment.Id },
                payment);
        }
        catch (BankUnavailableException)
        {
            return StatusCode(StatusCodes.Status502BadGateway);
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType<PostPaymentResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PostPaymentResponse>> GetPaymentAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var payment = await paymentsService.GetAsync(id, cancellationToken);
        return payment is null ? NotFound() : Ok(payment);
    }
}