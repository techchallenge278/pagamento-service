using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamento.Application.Events
{
    public interface IEventPublisher
    {
        Task PublishPagamentoConfirmadoAsync(Guid pedidoId);
        Task PublishPagamentoFalhouAsync(Guid pedidoId);
    }
}
