using FinanceTracker.Domain.Entities;
using FinanceTracker.Infrastructure.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Infrastructure.Persistence;

public sealed class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Workspace> Workspaces => Set<Workspace>();
    public DbSet<WorkspaceMember> WorkspaceMembers => Set<WorkspaceMember>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionSplit> TransactionSplits => Set<TransactionSplit>();
    public DbSet<Budget> Budgets => Set<Budget>();
    public DbSet<BudgetPeriod> BudgetPeriods => Set<BudgetPeriod>();
    public DbSet<SavingsGoal> SavingsGoals => Set<SavingsGoal>();
    public DbSet<RecurringTransaction> RecurringTransactions => Set<RecurringTransaction>();
    public DbSet<Attachment> Attachments => Set<Attachment>();
    public DbSet<ImportJob> ImportJobs => Set<ImportJob>();
    public DbSet<ExchangeRate> ExchangeRates => Set<ExchangeRate>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().HasIndex(x => x.Email).IsUnique();

        builder.Entity<Workspace>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.BaseCurrencyCode).HasMaxLength(3);
            entity.HasMany(x => x.Members)
                .WithOne(x => x.Workspace)
                .HasForeignKey(x => x.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<WorkspaceMember>(entity =>
        {
            entity.HasIndex(x => new { x.WorkspaceId, x.UserId }).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(256);
            entity.Property(x => x.DisplayName).HasMaxLength(120);
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasIndex(x => x.Token).IsUnique();
            entity.Property(x => x.Token).HasMaxLength(200);
        });

        builder.Entity<Account>(entity =>
        {
            entity.HasIndex(x => new { x.WorkspaceId, x.Name }).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.CurrencyCode).HasMaxLength(3);
        });

        builder.Entity<Category>(entity =>
        {
            entity.HasIndex(x => new { x.WorkspaceId, x.Name, x.Type }).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.ColorHex).HasMaxLength(16);
        });

        builder.Entity<Transaction>(entity =>
        {
            entity.HasIndex(x => new { x.WorkspaceId, x.OccurredAtUtc, x.AccountId, x.CategoryId });
            entity.Property(x => x.CurrencyCode).HasMaxLength(3);
            entity.Property(x => x.BaseCurrencyCode).HasMaxLength(3);
            entity.Property(x => x.Description).HasMaxLength(300);
            entity.HasMany(x => x.Splits)
                .WithOne(x => x.Transaction)
                .HasForeignKey(x => x.TransactionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<TransactionSplit>(entity =>
        {
            entity.Property(x => x.Notes).HasMaxLength(300);
        });

        builder.Entity<Budget>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.CurrencyCode).HasMaxLength(3);
        });

        builder.Entity<SavingsGoal>(entity =>
        {
            entity.Property(x => x.Name).HasMaxLength(150);
            entity.Property(x => x.CurrencyCode).HasMaxLength(3);
        });

        builder.Entity<RecurringTransaction>(entity =>
        {
            entity.Property(x => x.Title).HasMaxLength(150);
            entity.Property(x => x.CurrencyCode).HasMaxLength(3);
            entity.Property(x => x.BaseCurrencyCode).HasMaxLength(3);
            entity.HasIndex(x => new { x.WorkspaceId, x.NextOccurrenceUtc, x.IsActive });
        });

        builder.Entity<Attachment>(entity =>
        {
            entity.Property(x => x.FileName).HasMaxLength(300);
            entity.Property(x => x.ContentType).HasMaxLength(120);
            entity.Property(x => x.StorageKey).HasMaxLength(500);
        });

        builder.Entity<ExchangeRate>(entity =>
        {
            entity.HasIndex(x => new { x.WorkspaceId, x.SourceCurrencyCode, x.TargetCurrencyCode, x.EffectiveDate }).IsUnique();
            entity.Property(x => x.SourceCurrencyCode).HasMaxLength(3);
            entity.Property(x => x.TargetCurrencyCode).HasMaxLength(3);
        });

        foreach (var entityType in builder.Model.GetEntityTypes())
        {
            var rowVersion = entityType.FindProperty("RowVersion");
            if (rowVersion is not null)
            {
                rowVersion.IsConcurrencyToken = true;
            }
        }
    }
}
