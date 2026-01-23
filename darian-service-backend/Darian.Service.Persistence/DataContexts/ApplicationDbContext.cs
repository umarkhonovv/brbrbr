using Darian.Service.Domain.Common.Entities;
using Darian.Service.Domain.Entities.Assets;
using Darian.Service.Domain.Entities.Cars;
using Darian.Service.Domain.Entities.CashAccounts;
using Darian.Service.Domain.Entities.CashAccountTransactions;
using Darian.Service.Domain.Entities.CashExpenses;
using Darian.Service.Domain.Entities.Clients;
using Darian.Service.Domain.Entities.Commons;
using Darian.Service.Domain.Entities.Expenses;
using Darian.Service.Domain.Entities.Installments;
using Darian.Service.Domain.Entities.InventoryTransfers;
using Darian.Service.Domain.Entities.Invoices;
using Darian.Service.Domain.Entities.Items;
using Darian.Service.Domain.Entities.Notifications;
using Darian.Service.Domain.Entities.Purchases;
using Darian.Service.Domain.Entities.Requests;
using Darian.Service.Domain.Entities.Services;
using Darian.Service.Domain.Entities.Specifications;
using Darian.Service.Domain.Entities.Suppliers;
using Darian.Service.Domain.Entities.Tasks;
using Darian.Service.Domain.Entities.Tools;
using Darian.Service.Domain.Entities.Usages;
using Darian.Service.Domain.Entities.Users;
using Darian.Service.Domain.Entities.Warehouses;
using Darian.Service.Domain.Entities.Workers;
using Darian.Service.Domain.Entities.Writeoffs;
using Darian.Service.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace Darian.Service.Persistence.DataContexts;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<UserDevice> UserDevices { get; set; }

    public DbSet<User> Users { get; set; }

    public DbSet<UserRole> UserRoles { get; set; }

    public DbSet<UserStatus> UserStatuses { get; set; }

    public DbSet<Branch> Branches { get; set; }

    public DbSet<Region> Regions { get; set; }

    public DbSet<District> Districts { get; set; }

    public DbSet<Village> Villages { get; set; }

    public DbSet<Quarter> Quarters { get; set; }

    public DbSet<Client> Clients { get; set; }

    public DbSet<ClientGroup> ClientGroups { get; set; }

    public DbSet<ClientRequest> ClientRequests { get; set; }

    public DbSet<RequestStatus> ClientRequestStatuses { get; set; }

    public DbSet<ServiceEntity> Services { get; set; }

    public DbSet<ServiceType> ServiceTypes { get; set; }

    public DbSet<ServiceGroup> ServiceGroups { get; set; }

    public DbSet<Worker> Workers { get; set; }

    public DbSet<WorkerGroup> WorkerGroups { get; set; }

    public DbSet<RequestType> RequestTypes { get; set; }

    public DbSet<Asset> Assets { get; set; }

    public DbSet<Item> Items { get; set; }

    public DbSet<ItemBrand> ItemBrands { get; set; }

    public DbSet<ItemGroup> ItemGroups { get; set; }

    public DbSet<ItemModel> ItemModels { get; set; }

    public DbSet<Specification> Specifications { get; set; }

    public DbSet<SpecificationLine> SpecificationsLines { get; set; }

    public DbSet<Warehouse> Warehouses { get; set; }

    public DbSet<BinLocation> BinLocations { get; set; }

    public DbSet<BinLocationCell> BinLocationCells { get; set; }

    public DbSet<InventoryTransfer> InventoryTransfers { get; set; }

    public DbSet<InventoryTransferLine> InventoryTransferLines { get; set; }

    public DbSet<InventoryTransferStatus> InventoryTransferStatuses { get; set; }

    public DbSet<ItemWarehouse> ItemWarehouses { get; set; }

    public DbSet<WriteOff> WriteOffs { get; set; }

    public DbSet<WriteOffStatus> WriteOffStatuses { get; set; }

    public DbSet<WriteOffReason> WriteOffReasons { get; set; }

    public DbSet<PurchaseDocument> PurchaseDocuments { get; set; }

    public DbSet<PurchaseDocumentLine> PurchaseDocumentLines { get; set; }

    public DbSet<Supplier> Suppliers { get; set; }

    public DbSet<AuditLog> AuditLogs { get; set; }

    public DbSet<UserNotification> UserNotifications { get; set; }

    public DbSet<Tool> Tools { get; set; }

    public DbSet<ToolLine> ToolLines { get; set; }

    public DbSet<ToolBrand> ToolBrands { get; set; }

    public DbSet<ToolAsset> ToolAssets { get; set; }

    public DbSet<Installment> Installments { get; set; }

    public DbSet<InstallmentAsset> InstallmentAssets { get; set; }

    //Usages
    public DbSet<Usage> Usages { get; set; }

    public DbSet<UsageItem> UsageItems { get; set; }

    public DbSet<Invoice> Invoices { get; set; }

    public DbSet<InvoiceLines> InvoiceLines { get; set; }

    public DbSet<InvoiceStatus> InvoiceStatuses { get; set; }

    //Cashes
    public DbSet<CashAccount> CashAccounts { get; set; }

    public DbSet<CashExpense> CashExpenses { get; set; }
    public DbSet<CashExpenseLine> CashExpenseLines { get; set; }

    public DbSet<CashAccountTransaction> CashAccountTransactions { get; set; }
    public DbSet<CashAccountTransactionLine> CashAccountTransactionLines { get; set; }

    //
    public DbSet<RequestDraftStatus> RequestDraftStatus { get; set; }
    public DbSet<ClientRequestDraft> ClientRequestDrafts { get; set; }
    public DbSet<ClientRequestDraftComment> ClientRequestDraftComments { get; set; }

    // 
    public DbSet<ClientRequestComment> ClientRequestComments { get; set; }

    //
    public DbSet<TaskEntity> Tasks { get; set; }
    public DbSet<TaskComment> TaskComments { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Expense> Expenses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;

            if (clrType == null || clrType == typeof(User))
                continue;

            if (typeof(AuditableEntity).IsAssignableFrom(clrType) && clrType != typeof(AuditableEntity))
            {
                modelBuilder.Entity(clrType)
                    .HasOne(typeof(User), nameof(AuditableEntity.CreatedBy))
                    .WithMany()
                    .HasForeignKey(nameof(AuditableEntity.CreatedById))
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);

                modelBuilder.Entity(clrType)
                    .Navigation(nameof(AuditableEntity.CreatedBy))
                    .AutoInclude();

                modelBuilder.Entity(clrType)
                    .HasOne(typeof(User), nameof(AuditableEntity.ModifiedBy))
                    .WithMany()
                    .HasForeignKey(nameof(AuditableEntity.ModifiedById))
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);

                modelBuilder.Entity(clrType)
                    .Navigation(nameof(AuditableEntity.ModifiedBy))
                    .AutoInclude();
            }

            if (typeof(SoftDeletedEntity).IsAssignableFrom(clrType) && clrType != typeof(SoftDeletedEntity))
            {
                modelBuilder.Entity(clrType)
                    .HasOne(typeof(User), nameof(SoftDeletedEntity.CanceledBy))
                    .WithMany()
                    .HasForeignKey(nameof(SoftDeletedEntity.CanceledById))
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired(false);

                modelBuilder.Entity(clrType)
                    .Navigation(nameof(SoftDeletedEntity.CanceledBy))
                    .AutoInclude();
            }
        }

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}