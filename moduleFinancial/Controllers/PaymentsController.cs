using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.UseCases.Payments;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace moduleFinancial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IRegisterPaymentUseCase _registerPaymentUseCase;

    public PaymentsController(IRegisterPaymentUseCase registerPaymentUseCase)
    {
        _registerPaymentUseCase = registerPaymentUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(RegisterPaymentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterPayment([FromBody] RegisterPaymentRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _registerPaymentUseCase.ExecuteAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction("GetInvoiceDetail", "Invoices", new { invoiceId = request.InvoiceId }, result.Value);
    }
}
