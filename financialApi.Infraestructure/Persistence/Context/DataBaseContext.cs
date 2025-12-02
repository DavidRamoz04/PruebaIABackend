using Microsoft.EntityFrameworkCore;
using financialApi.Infraestructure.Persistence.Entities;

namespace financialApi.Infraestructure.Persistence.Context
{
    public class DataBaseContext : DbContext
    {
        public DataBaseContext(DbContextOptions<DataBaseContext> options) : base(options) { }

        public DbSet<UserAccountData> UserAccounts => Set<UserAccountData>();
        public DbSet<RoleData> Roles => Set<RoleData>();
        public DbSet<UserRoleData> UserRoles => Set<UserRoleData>();
        public DbSet<ResidentData> Residents => Set<ResidentData>();
        public DbSet<InvoiceData> Invoices => Set<InvoiceData>();
        public DbSet<InvoiceItemData> InvoiceItems => Set<InvoiceItemData>();
        public DbSet<InvoiceStatusData> InvoiceStatuses => Set<InvoiceStatusData>();
        public DbSet<ChargeTypeData> ChargeTypes => Set<ChargeTypeData>();
        public DbSet<PaymentMethodData> PaymentMethods => Set<PaymentMethodData>();
        public DbSet<PaymentData> Payments => Set<PaymentData>();
        public DbSet<AuditLogData> AuditLogs => Set<AuditLogData>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DataBaseContext).Assembly);
        }
    }
}
