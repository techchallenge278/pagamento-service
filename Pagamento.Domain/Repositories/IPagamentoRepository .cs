using Pagamento.Domain.Shared.Repositories;
using Pagamento.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;

namespace Pagamento.Domain.Repositories
{
    public interface IPagamentoRepository : IRepository<PagamentoEntity>
    {
  
        /// <summary>
        /// Busca pagamentos por status
        /// </summary>
        Task<IEnumerable<PagamentoEntity>> GetByStatusAsync(PagamentoStatus status, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);

        /// <summary>
        /// Busca um pagamento pelo PreferenceId
        /// </summary>
        Task<PagamentoEntity?> GetByPreferenceIdAsync(string preferenceId, CancellationToken cancellationToken = default);

        Task<PagamentoEntity?> GetByPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default); 
    }
}
