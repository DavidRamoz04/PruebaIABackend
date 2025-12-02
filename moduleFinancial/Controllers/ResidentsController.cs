using System;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.UseCases.Residents;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace moduleFinancial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResidentsController : ControllerBase
{
    private readonly IRegisterResidentUseCase _registerResidentUseCase;
    private readonly IResidentQueries _residentQueries;
    private readonly IGetResidentInvoiceHistoryUseCase _getResidentInvoiceHistoryUseCase;

    public ResidentsController(
        IRegisterResidentUseCase registerResidentUseCase,
        IResidentQueries residentQueries,
        IGetResidentInvoiceHistoryUseCase getResidentInvoiceHistoryUseCase)
    {
        _registerResidentUseCase = registerResidentUseCase;
        _residentQueries = residentQueries;
        _getResidentInvoiceHistoryUseCase = getResidentInvoiceHistoryUseCase;
    }

    [HttpPost]
    [ProducesResponseType(typeof(RegisterResidentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterResident([FromBody] RegisterResidentRequestDto request, CancellationToken cancellationToken)
    {
        var result = await _registerResidentUseCase.ExecuteAsync(request, cancellationToken);
        if (result.IsFailure)
        {
            return BadRequest(result.Error);
        }

        return CreatedAtAction(nameof(GetResidentByUserId), new { userId = result.Value!.UserId }, result.Value);
    }

    [HttpGet("by-user/{userId:guid}")]
    [ProducesResponseType(typeof(ResidentSummaryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetResidentByUserId(Guid userId, CancellationToken cancellationToken)
    {
        var resident = await _residentQueries.GetByUserIdAsync(userId, cancellationToken);
        if (resident is null)
        {
            return NotFound();
        }

        return Ok(resident);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<ResidentSummaryDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllResidents(CancellationToken cancellationToken)
    {
        var residents = await _residentQueries.GetAllAsync(cancellationToken);
        return Ok(residents);
    }

    [HttpGet("history/{userId:guid}")]
    [ProducesResponseType(typeof(ResidentInvoiceHistoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetResidentInvoiceHistory(Guid userId, CancellationToken cancellationToken)
    {
        var result = await _getResidentInvoiceHistoryUseCase.ExecuteAsync(userId, cancellationToken);
        if (result.IsFailure)
        {
            if (string.Equals(result.Error, "No se encontró un residente asociado al usuario.", StringComparison.Ordinal))
            {
                return NotFound(result.Error);
            }

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }
}
