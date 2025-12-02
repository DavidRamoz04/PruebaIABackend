using System;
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

namespace financialApi.Application.UseCases.Payments;

public class RegisterPaymentUseCase : IRegisterPaymentUseCase
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IPaymentMethodRepository _paymentMethodRepository;
    private readonly IInvoiceStatusRepository _invoiceStatusRepository;
    private readonly IUserRepository _userRepository;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly ICurrentUserService _currentUserService;

    public RegisterPaymentUseCase(
        IInvoiceRepository invoiceRepository,
        IPaymentRepository paymentRepository,
        IPaymentMethodRepository paymentMethodRepository,
        IInvoiceStatusRepository invoiceStatusRepository,
        IUserRepository userRepository,
        IDateTimeProvider dateTimeProvider,
        ICurrentUserService currentUserService)
    {
        _invoiceRepository = invoiceRepository;
        _paymentRepository = paymentRepository;
        _paymentMethodRepository = paymentMethodRepository;
        _invoiceStatusRepository = invoiceStatusRepository;
        _userRepository = userRepository;
        _dateTimeProvider = dateTimeProvider;
        _currentUserService = currentUserService;
    }

    public async Task<OperationResult<RegisterPaymentResponseDto>> ExecuteAsync(RegisterPaymentRequestDto request, CancellationToken cancellationToken = default)
    {
        if (request is null)
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure("La solicitud es obligatoria.");
        }

        if (request.InvoiceId == Guid.Empty)
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure("El identificador de la factura es obligatorio.");
        }

        if (request.Amount <= 0)
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure("El valor del pago debe ser mayor que cero.");
        }

        if (request.PaymentDate == default)
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure("La fecha de pago es obligatoria.");
        }

        var invoice = await _invoiceRepository.GetByIdAsync(request.InvoiceId, cancellationToken);
        if (invoice is null)
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure("La factura no existe.");
        }

        var currentStatus = await _invoiceStatusRepository.GetByIdAsync(invoice.InvoiceStatusId, cancellationToken);
        if (currentStatus is null)
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure("El estado actual de la factura no está configurado.");
        }

        if (string.Equals(currentStatus.Code, InvoiceStatusCodes.Cancelada, StringComparison.OrdinalIgnoreCase))
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure("La factura ya se encuentra cancelada.");
        }

        if (request.PaymentDate < invoice.IssueDate)
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure("La fecha de pago no puede ser anterior a la fecha de emisión de la factura.");
        }

        Guid? paymentMethodId = null;
        if (!string.IsNullOrWhiteSpace(request.PaymentMethodCode))
        {
            var paymentMethod = await _paymentMethodRepository.GetByCodeAsync(request.PaymentMethodCode, cancellationToken);
            if (paymentMethod is null)
            {
                return OperationResult<RegisterPaymentResponseDto>.Failure($"El método de pago '{request.PaymentMethodCode}' no existe.");
            }

            paymentMethodId = paymentMethod.PaymentMethodId;
        }

        try
        {
            var totalPaidBefore = await _paymentRepository.GetTotalPaidAsync(invoice.InvoiceId, cancellationToken);
            var newTotalPaid = totalPaidBefore + request.Amount;
            var balance = Math.Round(invoice.TotalAmount - newTotalPaid, 2, MidpointRounding.AwayFromZero);

            var currentUserId = await ResolveCurrentUserIdAsync(cancellationToken);
            var payment = Payment.Create(
                invoice.InvoiceId,
                request.PaymentDate,
                request.Amount,
                request.IsAbono,
                paymentMethodId,
                request.Reference,
                currentUserId,
                _dateTimeProvider.UtcNow);

            await _paymentRepository.AddAsync(payment, cancellationToken);

            string resultStatusCode = currentStatus.Code;
            if (balance <= 0)
            {
                var cancelledStatus = await _invoiceStatusRepository.GetByCodeAsync(InvoiceStatusCodes.Cancelada, cancellationToken);
                if (cancelledStatus is null)
                {
                    return OperationResult<RegisterPaymentResponseDto>.Failure("No se encontró el estado 'CANCELADA' para actualizar la factura.");
                }

                invoice.SetStatus(cancelledStatus.InvoiceStatusId);
                await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
                resultStatusCode = cancelledStatus.Code;
            }

            var response = new RegisterPaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                Balance = Math.Max(balance, 0),
                InvoiceStatusCode = resultStatusCode
            };

            return OperationResult<RegisterPaymentResponseDto>.Success(response);
        }
        catch (DomainException ex)
        {
            return OperationResult<RegisterPaymentResponseDto>.Failure(ex.Message);
        }
    }

    private async Task<Guid?> ResolveCurrentUserIdAsync(CancellationToken cancellationToken)
    {
        var currentUserId = _currentUserService.GetCurrentUserId();
        if (currentUserId is null || currentUserId == Guid.Empty)
        {
            return null;
        }

        var user = await _userRepository.GetByIdAsync(currentUserId.Value, cancellationToken);
        return user is null ? null : currentUserId;
    }
}
