using Microsoft.EntityFrameworkCore;
using Pagamento.Domain.ValueObjects;
using Pagamento.Infrastructure.Data;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;

namespace Pagamento.Domain.Repositories
{
    public class PagamentoRepository : RepositoryBase<PagamentoEntity>, IPagamentoRepository
    {
        public PagamentoRepository(PagamentoDbContext context) : base(context)
        {
        }

        public async Task<PagamentoEntity?> GetByPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId, cancellationToken);
        }

        public async Task<IEnumerable<PagamentoEntity>> GetByStatusAsync(PagamentoStatus status, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            return await DbSet
                .Where(p => p.Status == status)
                .OrderByDescending(p => p.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
        }

        public async Task<PagamentoEntity?> GetByPreferenceIdAsync(string preferenceId, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(preferenceId))
                return null;

            return await DbSet
                .FirstOrDefaultAsync(p => p.PreferenceId == preferenceId, cancellationToken);
        }
    }
}
