using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;
using Pagamento.Domain.Shared.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Pagamento.Infrastructure.Data;

/// <summary>
/// DbContext para o Payment Service
/// </summary>
public class PagamentoDbContext : DbContext
{
    public DbSet<PagamentoEntity> Pagamentos { get; set; }

    public PagamentoDbContext(DbContextOptions<PagamentoDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configurar as propriedades de data para todas as entidades que herdam de Entity
        ConfigureEntityDateTimeProperties(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PagamentoDbContext).Assembly);
    }

    private static void ConfigureEntityDateTimeProperties(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes()
            .Where(et => typeof(Entity).IsAssignableFrom(et.ClrType)))
        {
            ConfigureCreatedAtProperty(entityType);
            ConfigureUpdatedAtProperty(entityType);
        }
    }

    private static void ConfigureCreatedAtProperty(Microsoft.EntityFrameworkCore.Metadata.IMutableEntityType entityType)
    {
        var createdAtProperty = entityType.FindProperty(nameof(Entity.CreatedAt));
        if (createdAtProperty != null && createdAtProperty.ClrType == typeof(DateTime))
        {
            createdAtProperty.SetValueConverter(
                new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
                    v => v.ToUniversalTime(),
                    v => DateTime.SpecifyKind(v, DateTimeKind.Utc).ToLocalTime()
                )
            );
        }
    }

    private static void ConfigureUpdatedAtProperty(Microsoft.EntityFrameworkCore.Metadata.IMutableEntityType entityType)
    {
        var updatedAtProperty = entityType.FindProperty(nameof(Entity.UpdatedAt));
        if (updatedAtProperty != null && updatedAtProperty.ClrType == typeof(DateTime?))
        {
            updatedAtProperty.SetValueConverter(
                new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime?, DateTime?>(
                    v => v.HasValue ? v.Value.ToUniversalTime() : (DateTime?)null,
                    v => v.HasValue ? DateTime.SpecifyKind(v.Value, DateTimeKind.Utc).ToLocalTime() : (DateTime?)null
                )
            );
        }
    }
}

