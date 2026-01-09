using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamento.Application.Events
{
    public class EventPublisher : IEventPublisher
    {
        public Task PublishPagamentoConfirmadoAsync(Guid pedidoId)
        {
            Console.WriteLine($"[EVENT] PagamentoConfirmado para PedidoId {pedidoId}");
            return Task.CompletedTask;
        }

        public Task PublishPagamentoFalhouAsync(Guid pedidoId)
        {
            Console.WriteLine($"[EVENT] PagamentoFalhou para PedidoId {pedidoId}");
            return Task.CompletedTask;
        }
    }
}
