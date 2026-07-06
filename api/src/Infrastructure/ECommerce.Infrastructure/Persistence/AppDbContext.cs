using ECommerce.Application.Abstractions.CurrentUser;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<IdentityUser<Guid>, IdentityRole<Guid>, Guid>
{
    private readonly ICurrentUserService _currentUserService;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentUserService currentUserService)
        : base(options)
    {
        _currentUserService = currentUserService;
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(builder =>
        {
            builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
            builder.Property(x => x.Description).HasColumnType("text");
            builder.Property(x => x.Price).HasPrecision(18, 2);
            builder.Property(x => x.ImageUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<Category>(builder =>
        {
            builder.Property(x => x.Name).HasMaxLength(120).IsRequired();
            builder.Property(x => x.Description).HasColumnType("text");
        });

        modelBuilder.Entity<Order>(builder =>
        {
            builder.Property(x => x.TotalAmount).HasPrecision(18, 2);
        });

        modelBuilder.Entity<OrderItem>(builder =>
        {
            builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
        });

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(AppDbContext)
                    .GetMethod(nameof(SetSoftDeleteFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)?
                    .MakeGenericMethod(entityType.ClrType);

                method?.Invoke(null, new object[] { modelBuilder });
            }
        }
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var user = _currentUserService.UserEmail ?? "system";

        var entries = ChangeTracker.Entries<BaseEntity>().ToList();

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.CreatedBy = user;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Entity.UpdatedBy = user;
            }

            if (entry.State == EntityState.Deleted)
            {
                entry.State = EntityState.Modified;
                entry.Entity.IsDeleted = true;
                entry.Entity.DeletedAt = now;
                entry.Entity.DeletedBy = user;
            }
        }

        foreach (var entry in entries)
        {
            if (entry.State == EntityState.Added)
            {
                AuditLogs.Add(new AuditLog
                {
                    EntityName = entry.Entity.GetType().Name,
                    EntityId = entry.Entity.Id,
                    Action = "Create",
                    Timestamp = now,
                    UserId = _currentUserService.UserId ?? Guid.Empty.ToString(),
                    UserEmail = user
                });
            }
            else if (entry.State == EntityState.Modified && !entry.Entity.IsDeleted)
            {
                AuditLogs.Add(new AuditLog
                {
                    EntityName = entry.Entity.GetType().Name,
                    EntityId = entry.Entity.Id,
                    Action = "Update",
                    Timestamp = now,
                    UserId = _currentUserService.UserId ?? Guid.Empty.ToString(),
                    UserEmail = user
                });
            }
            else if (entry.State == EntityState.Modified && entry.Entity.IsDeleted)
            {
                AuditLogs.Add(new AuditLog
                {
                    EntityName = entry.Entity.GetType().Name,
                    EntityId = entry.Entity.Id,
                    Action = "Delete",
                    Timestamp = now,
                    UserId = _currentUserService.UserId ?? Guid.Empty.ToString(),
                    UserEmail = user
                });
            }
        }

        return await base.SaveChangesAsync(cancellationToken);
    }

    private static void SetSoftDeleteFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : BaseEntity
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e => !e.IsDeleted);
    }
}
