using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.UseCases.Invoices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace moduleFinancial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly ICreateInvoiceUseCase _createInvoiceUseCase;
    private readonly IGetResidentInvoiceSummariesUseCase _getResidentInvoiceSummariesUseCase;
    private readonly IGetAdminInvoiceSummariesUseCase _getAdminInvoiceSummariesUseCase;
    private readonly IGetInvoiceDetailUseCase _getInvoiceDetailUseCase;

    public InvoicesController(
        ICreateInvoiceUseCase createInvoiceUseCase,
        IGetResidentInvoiceSummariesUseCase getResidentInvoiceSummariesUseCase,
        IGetAdminInvoiceSummariesUseCase getAdminInvoiceSummariesUseCase,
        IGetInvoiceDetailUseCase getInvoiceDetailUseCase)
    {
        _createInvoiceUseCase = createInvoiceUseCase;
        _getResidentInvoiceSummariesUseCase = getResidentInvoiceSummariesUseCase;
        _getAdminInvoiceSummariesUseCase = getAdminInvoiceSummariesUseCase;
        _getInvoiceDetailUseCase = getInvoiceDetailUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateInvoiceResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _createInvoiceUseCase.ExecuteAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetInvoiceDetail), new { invoiceId = result.Value!.InvoiceId }, result.Value);
    }

    [HttpGet("resident/{residentId:guid}")]
    [ProducesResponseType(typeof(IReadOnlyCollection<InvoiceSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetResidentInvoices(Guid residentId, [FromQuery] InvoiceSummaryFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _getResidentInvoiceSummariesUseCase.ExecuteAsync(residentId, filter, cancellationToken);
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpGet("admin")]
    [ProducesResponseType(typeof(IReadOnlyCollection<InvoiceSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAdminInvoices([FromQuery] InvoiceSummaryFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _getAdminInvoiceSummariesUseCase.ExecuteAsync(filter, cancellationToken);
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpGet("{invoiceId:guid}")]
    [ProducesResponseType(typeof(InvoiceDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetInvoiceDetail(Guid invoiceId, CancellationToken cancellationToken)
    {
        var result = await _getInvoiceDetailUseCase.ExecuteAsync(invoiceId, cancellationToken);
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
