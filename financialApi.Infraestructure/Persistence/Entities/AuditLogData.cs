using System;

namespace financialApi.Infraestructure.Persistence.Entities;

public class AuditLogData
{
    public Guid AuditId { get; set; }
    public string TableName { get; set; } = string.Empty;
    public string RecordPk { get; set; } = string.Empty;
    public string Operation { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }
    public Guid? ChangedByUserId { get; set; }
    public string? OldRow { get; set; }
    public string? NewRow { get; set; }

    public UserAccountData? ChangedByUser { get; set; }
}
