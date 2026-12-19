using Microsoft.EntityFrameworkCore;
using RoomLedger.Application.Common.Interfaces;
using RoomLedger.Domain.Common;
using RoomLedger.Domain.Entities;

namespace RoomLedger.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<OtpCode> OtpCodes => Set<OtpCode>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<IouExpense> IouExpenses => Set<IouExpense>();
    public DbSet<IouExpenseShare> IouExpenseShares => Set<IouExpenseShare>();
    public DbSet<IouParticipant> IouParticipants => Set<IouParticipant>();
    public DbSet<IouSettlement> IouSettlements => Set<IouSettlement>();
    public DbSet<Settlement> Settlements => Set<Settlement>();               
    public DbSet<RecurringBill> RecurringBills => Set<RecurringBill>();
    public DbSet<BillSplit> BillSplits => Set<BillSplit>();
    public DbSet<PoolContribution> PoolContributions => Set<PoolContribution>();
    public DbSet<PoolMonthlyTarget> PoolMonthlyTargets => Set<PoolMonthlyTarget>();
    public DbSet<PoolMonthlyMember> PoolMonthlyMembers => Set<PoolMonthlyMember>();
    public DbSet<PoolExpense> PoolExpenses => Set<PoolExpense>();
    public DbSet<ExpenseItem> ExpenseItems => Set<ExpenseItem>();
    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<IouItem> IouItems => Set<IouItem>();
    public DbSet<IouItemAssignment> IouItemAssignments => Set<IouItemAssignment>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<EmailTemplate> EmailTemplates => Set<EmailTemplate>();
    public DbSet<UserPushSubscription> UserPushSubscriptions => Set<UserPushSubscription>();
    public DbSet<ElectricityAccount> ElectricityAccounts => Set<ElectricityAccount>();
    public DbSet<ElectricityBill> ElectricityBills => Set<ElectricityBill>();
    public DbSet<ElectricityCheckLog> ElectricityCheckLogs => Set<ElectricityCheckLog>();
    public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

    public override Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var istNow = IndianTime.Now;

        foreach (var entry in ChangeTracker.Entries<BaseEntity>())
        {
            if (entry.State == EntityState.Added && (entry.Entity.CreatedAt == default || entry.Entity.CreatedAt == DateTime.MinValue))
            {
                entry.Entity.CreatedAt = istNow;
            }
        }

        foreach (var entry in ChangeTracker.Entries<Notification>())
        {
            if (entry.State == EntityState.Added && (entry.Entity.CreatedAt == default || entry.Entity.CreatedAt == DateTime.MinValue))
            {
                entry.Entity.CreatedAt = istNow;
            }
        }

        return base.SaveChangesAsync(ct);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map every table's primary key column from "Id" to "<Entity>Id"
        MapPrimaryKey<User>(modelBuilder, "UserId");
        MapPrimaryKey<RefreshToken>(modelBuilder, "RefreshTokenId");
        MapPrimaryKey<OtpCode>(modelBuilder, "OtpCodeId");
        MapPrimaryKey<Group>(modelBuilder, "GroupId");
        MapPrimaryKey<GroupMember>(modelBuilder, "GroupMemberId");
        MapPrimaryKey<IouExpense>(modelBuilder, "IouExpenseId");
        MapPrimaryKey<IouExpenseShare>(modelBuilder, "IouExpenseShareId");
        MapPrimaryKey<IouParticipant>(modelBuilder, "IouParticipantId");
        MapPrimaryKey<IouSettlement>(modelBuilder, "IouSettlementId");
        MapPrimaryKey<Settlement>(modelBuilder, "SettlementId");
        MapPrimaryKey<RecurringBill>(modelBuilder, "RecurringBillId");
        MapPrimaryKey<BillSplit>(modelBuilder, "BillSplitId");
        MapPrimaryKey<PoolContribution>(modelBuilder, "PoolContributionId");
        MapPrimaryKey<PoolMonthlyTarget>(modelBuilder, "PoolMonthlyTargetId");
        MapPrimaryKey<PoolMonthlyMember>(modelBuilder, "PoolMonthlyMemberId");
        MapPrimaryKey<PoolExpense>(modelBuilder, "PoolExpenseId");
        MapPrimaryKey<ExpenseItem>(modelBuilder, "ExpenseItemId");
        MapPrimaryKey<ExpenseCategory>(modelBuilder, "ExpenseCategoryId");
        MapPrimaryKey<AuditLog>(modelBuilder, "AuditLogId");
        MapPrimaryKey<IouItem>(modelBuilder, "IouItemId");
        MapPrimaryKey<IouItemAssignment>(modelBuilder, "IouItemAssignmentId");
        MapPrimaryKey<Notification>(modelBuilder, "NotificationId");
        MapPrimaryKey<EmailTemplate>(modelBuilder, "EmailTemplateId");
        MapPrimaryKey<UserPushSubscription>(modelBuilder, "UserPushSubscriptionId");
        MapPrimaryKey<ElectricityAccount>(modelBuilder, "ElectricityAccountId");
        MapPrimaryKey<ElectricityBill>(modelBuilder, "ElectricityBillId");
        MapPrimaryKey<ElectricityCheckLog>(modelBuilder, "ElectricityCheckLogId");
        MapPrimaryKey<PaymentTransaction>(modelBuilder, "PaymentTransactionId");

        // Standardize FK column names to "<Role>UserId" while preserving C# property names
        modelBuilder.Entity<IouExpense>(entity =>
        {
            entity.Property(e => e.PaidById).HasColumnName("PaidByUserId");
        });

        modelBuilder.Entity<IouSettlement>(entity =>
        {
            entity.Property(e => e.PayerId).HasColumnName("PayerUserId");
            entity.Property(e => e.PayeeId).HasColumnName("PayeeUserId");
        });

        modelBuilder.Entity<PoolContribution>(entity =>
        {
            entity.Property(e => e.ContributionType).HasMaxLength(20).HasDefaultValue("Regular");
        });

        modelBuilder.Entity<PoolMonthlyTarget>(entity =>
        {
            entity.Property(e => e.PeriodMonth).HasMaxLength(7).IsRequired();
            entity.Property(e => e.BaseTarget).HasPrecision(18, 2);
            entity.Property(e => e.AdditionalTarget).HasPrecision(18, 2).HasDefaultValue(0m);
            entity.HasIndex(e => new { e.GroupId, e.PeriodMonth }).IsUnique();
            entity.HasOne<Group>().WithMany().HasForeignKey(e => e.GroupId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PoolMonthlyMember>(entity =>
        {
            entity.Property(e => e.PeriodMonth).HasMaxLength(7).IsRequired();
            entity.Property(e => e.BaseShare).HasPrecision(18, 2);
            entity.Property(e => e.AdditionalShare).HasPrecision(18, 2).HasDefaultValue(0m);
            entity.Property(e => e.IsActiveForMonth).HasDefaultValue(true);
            entity.HasIndex(e => new { e.GroupId, e.PeriodMonth, e.GroupMemberId }).IsUnique();
            entity.HasIndex(e => new { e.GroupId, e.PeriodMonth });
            entity.HasOne<Group>().WithMany().HasForeignKey(e => e.GroupId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne<GroupMember>().WithMany().HasForeignKey(e => e.GroupMemberId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PaymentTransaction>(entity =>
        {
            entity.HasIndex(e => e.YoupiOrderId).IsUnique();
            entity.HasIndex(e => new { e.GroupId, e.Status });
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.HasOne(e => e.Group).WithMany().HasForeignKey(e => e.GroupId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.PayerUser).WithMany().HasForeignKey(e => e.PayerUserId).OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void MapPrimaryKey<TEntity>(ModelBuilder modelBuilder, string columnName)
        where TEntity : class
    {
        modelBuilder.Entity<TEntity>(entity =>
        {
            entity.Property<int>("Id").HasColumnName(columnName);
        });
    }
}
