using MediatR;

namespace Pagamento.Application.Commands
{
    public class ConfirmPagamentoCommand : IRequest<ConfirmPagamentoCommandResult>
    {
        // <summary>
        /// ID do pedido a ser confirmado
        /// </summary>
        public Guid PedidoId { get; set; }

        /// <summary>
        /// ID da preferência de pagamento (recomendado)
        /// </summary>
        public string? PreferenceId { get; set; }

        /// <summary>
        /// ID do pagamento no gateway
        /// </summary>
        public string? PagamentoId { get; set; }



    }
    public class ConfirmPagamentoCommandResult
    {
        /// <summary>
        /// ID do pagamento no gateway
        /// </summary>
        public Guid PagamentoId { get; set; }

        /// <summary>
        /// ID do pedido processado
        /// </summary>
        public Guid PedidoId { get; set; }

        /// <summary>
        /// Status atual do pedido
        /// </summary>
        public string Status { get; set; } = string.Empty;

        /// <summary>
        /// Valor total do pedido
        /// </summary> 
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Data/hora da confirmação
        /// </summary>
        public DateTime ConfirmedAt { get; set; }

        /// <summary>
        /// Indica se o pagamento foi confirmado com sucesso
        /// </summary>
        public bool PagamentoConfirmed { get; set; }
    }
}
