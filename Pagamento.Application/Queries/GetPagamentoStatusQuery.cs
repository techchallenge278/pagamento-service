using MediatR;

namespace Pagamento.Application.Queries;

/// <summary>
/// Query para obter o status do pagamento de um pedido
/// </summary>
public class GetPagamentoStatusQuery : IRequest<GetPagamentoStatusQueryResult>
{
    /// <summary>
    /// ID do pedido
    /// </summary>
    public Guid PedidoId { get; set; }
}

/// <summary>
/// Resultado da query de status do pagamento
/// </summary>
public class GetPagamentoStatusQueryResult
{
    /// <summary>
    /// Indica se o pagamento foi encontrado
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Mensagem de erro, se houver
    /// </summary>
    public string? Error { get; set; }

    /// <summary>
    /// ID do pagamento
    /// </summary>
    public Guid? PagamentoId { get; set; }

    /// <summary>
    /// ID do pedido
    /// </summary>
    public Guid PedidoId { get; set; }

    /// <summary>
    /// Status do pagamento
    /// </summary>
    public string? Status { get; set; }

    /// <summary>
    /// Valor do pagamento
    /// </summary>
    public decimal? Amount { get; set; }

    /// <summary>
    /// QR Code do pagamento
    /// </summary>
    public string? QrCode { get; set; }

    /// <summary>
    /// ID da preferência no Mercado Pago
    /// </summary>
    public string? PreferenceId { get; set; }

    /// <summary>
    /// ID do pagamento no gateway
    /// </summary>
    public string? PagamentoIdGateway { get; set; }

    /// <summary>
    /// Data/hora de criação do pagamento
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Data/hora de confirmação do pagamento
    /// </summary>
    public DateTime? PaidAt { get; set; }
}

