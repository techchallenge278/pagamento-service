using Pagamento.Application.Common.Exceptions;
using Pagamento.Domain.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using Pagamento.Application.Queries;

namespace FastFood.Payment.Application.Queries;

/// <summary>
/// Handler para processar a query de status do pagamento
/// </summary>
public class GetPagamentoStatusQueryHandler : IRequestHandler<GetPagamentoStatusQuery, GetPagamentoStatusQueryResult>
{
    private readonly IPagamentoRepository _pagamentoRepository;
    private readonly ILogger<GetPagamentoStatusQueryHandler> _logger;

    public GetPagamentoStatusQueryHandler(
        IPagamentoRepository pagamentoRepository,
        ILogger<GetPagamentoStatusQueryHandler> logger)
    {
        _pagamentoRepository = pagamentoRepository;
        _logger = logger;
    }

    public async Task<GetPagamentoStatusQueryResult> Handle(GetPagamentoStatusQuery request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Buscando status do pagamento para pedido {PedidoId}", request.PedidoId);

        var pagamento = await _pagamentoRepository.GetByPedidoIdAsync(request.PedidoId, cancellationToken);

        if (pagamento == null)
        {
            _logger.LogWarning("Pagamento não encontrado para pedido {PedidoId}", request.PedidoId);
            return new GetPagamentoStatusQueryResult
            {
                Success = false,
                Error = $"Pagamento não encontrado para o pedido {request.PedidoId}",
                PedidoId = request.PedidoId
            };
        }

        _logger.LogInformation("Pagamento encontrado. PagamentoId: {PagamentoId}, Status: {Status}",
            pagamento.Id, pagamento.Status);

        return new GetPagamentoStatusQueryResult
        {
            Success = true,
            PagamentoId = pagamento.Id,
            PedidoId = pagamento.PedidoId,
            Status = pagamento.Status.ToString(),
            Amount = pagamento.Amount,
            QrCode = pagamento.QrCode,
            PreferenceId = pagamento.PreferenceId,
            PagamentoIdGateway = pagamento.PagamentoId,
            CreatedAt = pagamento.CreatedAt,
            PaidAt = pagamento.PaidAt
        };
    }
}

