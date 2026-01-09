namespace Pagamento.Application.Services;

/// <summary>
/// Cliente HTTP para comunicação com o Pedido Service
/// </summary>
public interface IPedidoServiceClient
{
    /// <summary>
    /// Atualiza o status de um pedido no Pedido Service
    /// </summary>
    Task<bool> UpdatePedidoStatusAsync(Guid orderId, string status, CancellationToken cancellationToken = default);
}

