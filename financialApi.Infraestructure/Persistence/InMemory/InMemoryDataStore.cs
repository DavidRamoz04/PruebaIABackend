using System;
using System.Collections.Generic;

namespace financialApi.Infraestructure.Persistence.InMemory;

public class InMemoryDataStore
{
    public List<UserAccountData> Users { get; } = new();
    public List<RoleData> Roles { get; } = new();
    public List<UserRoleData> UserRoles { get; } = new();
    public List<ResidentData> Residents { get; } = new();
    public List<InvoiceData> Invoices { get; } = new();
    public List<InvoiceItemData> InvoiceItems { get; } = new();
    public List<PaymentData> Payments { get; } = new();
    public List<InvoiceStatusData> InvoiceStatuses { get; } = new();
    public List<ChargeTypeData> ChargeTypes { get; } = new();
    public List<PaymentMethodData> PaymentMethods { get; } = new();

    public record UserAccountData(Guid UserId, string Username, string Email, string PasswordHash, bool IsActive, DateTime CreatedAt, DateTime? LastLoginAt);
    public record RoleData(Guid RoleId, string Code, string Name);
    public record UserRoleData(Guid UserId, Guid RoleId);
    public record ResidentData(Guid ResidentId, Guid UserId, string FullName, string? DocumentNumber, string ApartmentCode, string? Phone, bool IsActive);
    public record InvoiceData(Guid InvoiceId, Guid ResidentId, Guid InvoiceStatusId, string Prefix, string InvoiceNumber, string InvoiceCode, DateOnly IssueDate, DateOnly DueDate, DateOnly CutoffDate, decimal TotalAmount, string? Observation, DateTime CreatedAt, DateTime UpdatedAt);
    public record InvoiceItemData(Guid InvoiceItemId, Guid InvoiceId, Guid ChargeTypeId, string Description, decimal Quantity, decimal UnitAmount, decimal TotalAmount);
    public record PaymentData(Guid PaymentId, Guid InvoiceId, DateOnly PaymentDate, decimal Amount, bool IsAbono, Guid? PaymentMethodId, string Reference, Guid? CreatedByUserId, DateTime CreatedAt);
    public record InvoiceStatusData(Guid InvoiceStatusId, string Code, string Name);
    public record ChargeTypeData(Guid ChargeTypeId, string Code, string Name, string Description);
    public record PaymentMethodData(Guid PaymentMethodId, string Code, string Name, string Description);
}
