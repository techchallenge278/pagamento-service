using MediatR;
using Microsoft.Extensions.Logging;
using Pagamento.Application.Common.Exceptions;
using Pagamento.Application.Services;
using Pagamento.Domain.Repositories;
using Pagamento.Domain.Service;
using Pagamento.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Pagamento.Application.Commands
{
    public class ConfirmPagamentoCommandHandler
        : IRequestHandler<ConfirmPagamentoCommand, ConfirmPagamentoCommandResult>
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
            _pedidoServiceClient = pedidoServiceClient;
            _logger = logger;
        }

        public async Task<ConfirmPagamentoCommandResult> Handle(
            ConfirmPagamentoCommand request,
            CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Confirmando pagamento para pedido {PedidoId}",
                request.PedidoId);

            var pagamento =
                await _pagamentoRepository.GetByPedidoIdAsync(
                    request.PedidoId,
                    cancellationToken);

            if (pagamento == null && !string.IsNullOrWhiteSpace(request.PreferenceId))
            {
                pagamento =
                    await _pagamentoRepository.GetByPreferenceIdAsync(
                        request.PreferenceId,
                        cancellationToken);
            }

            if (pagamento == null)
            {
                throw new NotFoundException(
                    $"Pagamento não encontrado para o pedido {request.PedidoId}");
            }

            // Já aprovado
            if (pagamento.Status == PagamentoStatus.Approved)
            {
                return CriarResultado(pagamento, true);
            }

            // Verifica no gateway
            var aprovado =
                await _pagamentoService.VerifyPagamentoAsync(
                    pagamento.PreferenceId!);

            if (!aprovado)
            {
                return CriarResultado(pagamento, false);
            }

            var pagamentoId =
                request.PagamentoId ?? Guid.NewGuid().ToString();

            pagamento.Confirm(pagamentoId);

            await _pagamentoRepository.UpdateAsync(
                pagamento,
                cancellationToken);

            try
            {
                await _pedidoServiceClient.UpdatePedidoStatusAsync(
                    pagamento.PedidoId,
                    "Paid",
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao atualizar status do pedido {PedidoId}",
                    pagamento.PedidoId);
            }

            return CriarResultado(pagamento, true);
        }

        private static ConfirmPagamentoCommandResult CriarResultado(
            Pagamento.Domain.Entities.Pagamento pagamento,
            bool confirmado)
        {
            return new ConfirmPagamentoCommandResult
            {
                PagamentoId = pagamento.Id,
                PedidoId = pagamento.PedidoId,
                Status = pagamento.Status.ToString(),
                TotalAmount = pagamento.Amount,
                ConfirmedAt = pagamento.PaidAt
                              ?? pagamento.UpdatedAt
                              ?? pagamento.CreatedAt,
                PagamentoConfirmed = confirmado
            };
        }
    }
}
