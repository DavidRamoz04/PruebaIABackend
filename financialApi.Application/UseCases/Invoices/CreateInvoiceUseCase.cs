using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using financialApi.Application.Common;
using financialApi.Application.Constants;
using financialApi.Application.Models.Requests;
using financialApi.Application.Models.Responses;
using financialApi.Application.Repositories;
using financialApi.Application.Services;
using financialApi.Domain.Entities;
using financialApi.Domain.Exceptions;

namespace financialApi.Application.UseCases.Invoices;

public class CreateInvoiceUseCase : ICreateInvoiceUseCase
{
    private readonly IResidentRepository _residentRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IInvoiceStatusRepository _invoiceStatusRepository;
    private readonly IChargeTypeRepository _chargeTypeRepository;
    private readonly IInvoiceNumberGenerator _invoiceNumberGenerator;
    private readonly IDateTimeProvider _dateTimeProvider;

    public CreateInvoiceUseCase(
        IResidentRepository residentRepository,
        IInvoiceRepository invoiceRepository,
        IInvoiceStatusRepository invoiceStatusRepository,
        IChargeTypeRepository chargeTypeRepository,
        IInvoiceNumberGenerator invoiceNumberGenerator,
        IDateTimeProvider dateTimeProvider)
    {
        _residentRepository = residentRepository;
        _invoiceRepository = invoiceRepository;
        _invoiceStatusRepository = invoiceStatusRepository;
        _chargeTypeRepository = chargeTypeRepository;
        _invoiceNumberGenerator = invoiceNumberGenerator;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<OperationResult<CreateInvoiceResponseDto>> ExecuteAsync(CreateInvoiceRequestDto request, CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return OperationResult<CreateInvoiceResponseDto>.Failure("La solicitud es obligatoria.");
        }

        if (request.ResidentId == Guid.Empty)
        {
            return OperationResult<CreateInvoiceResponseDto>.Failure("El identificador del residente es obligatorio.");
        }

        if (request.Items is null || !request.Items.Any())
        {
            return OperationResult<CreateInvoiceResponseDto>.Failure("La factura debe contener al menos un ítem.");
        }

        var resident = await _residentRepository.GetByIdAsync(request.ResidentId, cancellationToken);
        if (resident is null || !resident.IsActive)
        {
            return OperationResult<CreateInvoiceResponseDto>.Failure("El residente no existe o está inactivo.");
        }

        var prefix = string.IsNullOrWhiteSpace(request.Prefix)
            ? _invoiceNumberGenerator.GeneratePrefix()
            : request.Prefix.Trim().ToUpperInvariant();

        var invoiceNumber = string.IsNullOrWhiteSpace(request.InvoiceNumber)
            ? _invoiceNumberGenerator.GenerateInvoiceNumber()
            : request.InvoiceNumber.Trim();

        var alreadyExists = await _invoiceRepository.ExistsByPrefixAndNumberAsync(prefix, invoiceNumber, cancellationToken);
        if (alreadyExists)
        {
            return OperationResult<CreateInvoiceResponseDto>.Failure("Ya existe una factura con el mismo prefijo y número.");
        }

        var status = await _invoiceStatusRepository.GetByCodeAsync(InvoiceStatusCodes.Activa, cancellationToken);
        if (status is null)
        {
            return OperationResult<CreateInvoiceResponseDto>.Failure("El estado de factura 'ACTIVA' no está configurado.");
        }

        var utcNow = _dateTimeProvider.UtcNow;

        try
        {
            var invoice = Invoice.Create(
                resident.ResidentId,
                status.InvoiceStatusId,
                prefix,
                invoiceNumber,
                request.IssueDate,
                request.DueDate,
                request.CutoffDate,
                request.Observation,
                utcNow);

            var chargeTypeCache = new Dictionary<string, ChargeType>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in request.Items)
            {
                if (!chargeTypeCache.TryGetValue(item.ChargeTypeCode, out var chargeType))
                {
                    chargeType = await _chargeTypeRepository.GetByCodeAsync(item.ChargeTypeCode, cancellationToken);
                    if (chargeType is null)
                    {
                        return OperationResult<CreateInvoiceResponseDto>.Failure($"El tipo de cargo '{item.ChargeTypeCode}' no existe.");
                    }

                    chargeTypeCache[item.ChargeTypeCode] = chargeType;
                }

                invoice.AddItem(chargeType.ChargeTypeId, item.Description, item.Quantity, item.UnitAmount);
            }

            await _invoiceRepository.AddAsync(invoice, cancellationToken);

            var response = new CreateInvoiceResponseDto
            {
                InvoiceId = invoice.InvoiceId,
                InvoiceCode = invoice.InvoiceCode,
                TotalAmount = invoice.TotalAmount
            };

            return OperationResult<CreateInvoiceResponseDto>.Success(response);
        }
        catch (DomainException ex)
        {
            return OperationResult<CreateInvoiceResponseDto>.Failure(ex.Message);
        }
    }
}
