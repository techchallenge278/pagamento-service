using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamento.Application.Commands
{
    public class ProcessCheckoutCommand : IRequest<ProcessCheckoutCommandResult>
    {
        /// <summary>
        /// ID do pedido a ser processado
        /// </summary>
        public Guid PedidoId { get; set; }

        /// <summary>
        /// Valor total do pedido
        /// </summary>
        public decimal Amount { get; set; }
    }



    // <summary>
    /// Resultado do processamento do checkout
    /// </summary>
    public class ProcessCheckoutCommandResult
    {
        /// <summary>
        /// ID do pagamento criado
        /// </summary>
        public Guid PagamentoId { get; set; }

        /// <summary>
        /// ID do pedido processado
        /// </summary>
        public Guid PedidoId { get; set; }

        /// <summary>
        /// QR Code gerado para pagamento
        /// </summary>
        public string QrCode { get; set; } = string.Empty;

        /// <summary>
        /// ID da preferência no Mercado Pago
        /// </summary>
        public string PreferenceId { get; set; } = string.Empty;

        /// <summary>
        /// Status atual do pagamento
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Valor total do pedido
        /// </summary> 
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Data/hora do processamento
        /// </summary>
        public DateTime ProcessedAt { get; set; }
    }
}