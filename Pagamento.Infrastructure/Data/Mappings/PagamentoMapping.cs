using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;


namespace Pagamento.Infrastructure.Data.Mappings;

/// <summary>
/// Configuração do mapeamento de Payment para o EF Core
/// </summary>
public class PagamentoMapping : IEntityTypeConfiguration<PagamentoEntity>
{
    public void Configure(EntityTypeBuilder<PagamentoEntity> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PedidoId)
            .IsRequired();

        builder.Property(p => p.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.Status)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(p => p.QrCode)
            .HasMaxLength(1000)
            .IsRequired(false);

        builder.Property(p => p.PreferenceId)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(p => p.PagamentoId)
            .HasMaxLength(200)
            .IsRequired(false);

        builder.Property(p => p.PaidAt)
            .IsRequired(false);

        builder.Property(p => p.CreatedAt)
            .IsRequired();

        builder.Property(p => p.UpdatedAt)
            .IsRequired(false);

        // Índices para melhor performance
        builder.HasIndex(p => p.PedidoId)
            .IsUnique();

        builder.HasIndex(p => p.PreferenceId)
            .IsUnique(false);

        builder.HasIndex(p => p.Status);
    }
}

