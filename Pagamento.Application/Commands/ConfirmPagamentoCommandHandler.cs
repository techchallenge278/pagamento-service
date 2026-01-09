using MediatR;
using Microsoft.Extensions.Logging;
using Pagamento.Application.Common.Exceptions;
using Pagamento.Application.Events;
using Pagamento.Application.Services;
using Pagamento.Domain.Entities;
using Pagamento.Domain.Repositories;
using Pagamento.Domain.Service;
using Pagamento.Domain.ValueObjects;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Pagamento.Application.Commands
{
    public class ConfirmPagamentoCommandHandler : IRequestHandler<ConfirmPagamentoCommand, ConfirmPagamentoCommandResult>
    {
        private readonly IPagamentoRepository _pagamentoRepository;
        private readonly IPagamentoService _pagamentoService;
        private readonly IPedidoServiceClient _pedidoServiceClient;
        private readonly ILogger<ConfirmPagamentoCommandHandler> _logger;

        public ConfirmPagamentoCommandHandler(
            IPagamentoRepository pagamentoRepository,
            IPagamentoService pagamentoService,
            IPedidoServiceClient pedidoServiceClient,
            ILogger<ConfirmPagamentoCommandHandler> logger)
        {
            _pagamentoRepository = pagamentoRepository;
            _pagamentoService = pagamentoService;
          
            _logger = logger;
        }

        public async Task<ConfirmPagamentoCommandResult> Handle(ConfirmPagamentoCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Confirmando pagamento para pedido {PedidoId}", request.PedidoId);

            // Buscar pagamento pelo OrderId ou PreferenceId
            var pagamento = await _pagamentoRepository.GetByPedidoIdAsync(request.PedidoId, cancellationToken);

            if (pagamento == null && !string.IsNullOrWhiteSpace(request.PreferenceId))
            {
                pagamento = await _pagamentoRepository.GetByPreferenceIdAsync(request.PreferenceId, cancellationToken);
            }

            if (pagamento == null)
            {
                _logger.LogWarning("Pagamento não encontrado para pedido {PedidoId}", request.PedidoId);
                throw new NotFoundException($"Pagamento não encontrado para o pedido {request.PedidoId}");
            }

            // Verificar se o pagamento já foi aprovado
            if (pagamento.Status == Pagamento.Domain.ValueObjects.PagamentoStatus.Approved)
            {
                _logger.LogInformation("Pagamento {PagamentoId} já está aprovado", pagamento.Id);
                return new ConfirmPagamentoCommandResult
                {
                    PagamentoId = pagamento.Id,
                    PedidoId = pagamento.PedidoId,
                    Status = pagamento.Status.ToString(),
                    TotalAmount = pagamento.Amount,
                    ConfirmedAt = pagamento.PaidAt ?? pagamento.UpdatedAt ?? pagamento.CreatedAt,
                    PagamentoConfirmed = true
                };
            }

            // Verificar pagamento no gateway
            var isApproved = await _pagamentoService.VerifyPagamentoAsync(pagamento.PreferenceId!);

            if (isApproved)
            {
                var pagamentoId = request.PagamentoId ?? Guid.NewGuid().ToString();
                pagamento.Confirm(pagamentoId);
                await _pagamentoRepository.UpdateAsync(pagamento, cancellationToken);

                _logger.LogInformation("Pagamento {PagamentoId} confirmado com sucesso para pedido {PedidoId}",
                    pagamento.Id, request.PedidoId);

                // Atualizar status do pedido no Order Service
                try
                {
                    await _pedidoServiceClient.UpdatePedidoStatusAsync(pagamento.PedidoId, "Paid", cancellationToken);
                    _logger.LogInformation("Status do pedido {PedidoId} atualizado para 'Paid' no Order Service", pagamento.PedidoId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao atualizar status do pedido {PedidoId} no Order Service", pagamento.PedidoId);
                    // Não falha o pagamento se não conseguir atualizar o pedido
                }

                return new ConfirmPagamentoCommandResult
                {
                    PagamentoId = pagamento.Id,
                    PedidoId = pagamento.PedidoId,
                    Status = pagamento.Status.ToString(),
                    TotalAmount = pagamento.Amount,
                    ConfirmedAt = pagamento.PaidAt!.Value,
                    PagamentoConfirmed = true
                };
            }
            else
            {
                _logger.LogWarning("Pagamento {PagamentoId} não foi aprovado no gateway", pagamento.Id);
                return new ConfirmPagamentoCommandResult
                {
                    PagamentoId = pagamento.Id,
                    PedidoId = pagamento.PedidoId,
                    Status = pagamento.Status.ToString(),
                    TotalAmount = pagamento.Amount,
                    ConfirmedAt = DateTime.UtcNow,
                    PagamentoConfirmed = false
                };
            }
        }
    }
}
