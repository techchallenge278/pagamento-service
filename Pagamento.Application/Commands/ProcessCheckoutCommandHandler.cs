using MediatR;
using Microsoft.Extensions.Logging;
using Pagamento.Application.Commands;
using Pagamento.Domain.Entities;
using Pagamento.Domain.Repositories;
using Pagamento.Domain.Service;
using System.ComponentModel.DataAnnotations;

namespace FastFood.Payment.Application.Commands;

public class ProcessCheckoutCommandHandler : IRequestHandler<ProcessCheckoutCommand, ProcessCheckoutCommandResult>
{
    private readonly IPagamentoRepository _pagamentoRepository;
    private readonly IPagamentoService _pagamentoService;
    private readonly ILogger<ProcessCheckoutCommandHandler> _logger;

    public ProcessCheckoutCommandHandler(
        IPagamentoRepository pagamentoRepository,
        IPagamentoService pagamentoService,
        ILogger<ProcessCheckoutCommandHandler> logger)
    {
        _pagamentoRepository = pagamentoRepository;
        _pagamentoService = pagamentoService;
        _logger = logger;
    }

    public async Task<ProcessCheckoutCommandResult> Handle(ProcessCheckoutCommand request, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Processando checkout para pedido {PedidoId} com valor {Amount}", request.PedidoId, request.Amount);

        //Verificar se já existe um pagamento para este pedido
       var existingPayment = await _pagamentoRepository.GetByPedidoIdAsync(request.PedidoId);
        if (existingPayment != null)
        {
            _logger.LogWarning("Já existe um pagamento para o pedido {PedidoId}", request.PedidoId);
            throw new ValidationException($"Já existe um pagamento para o pedido {request.PedidoId}");
        }

        // Criar novo pagamento
        var pagamento = Pagamento.Domain.Entities.Pagamento.Create(request.PedidoId, request.Amount);

        _logger.LogInformation("Chamando IPagamentoService: {Type}",
        _pagamentoService.GetType().FullName);

        // Gerar QR Code via serviço de pagamento
        var (qrCode, preferenceId) = await _pagamentoService.GenerateQrCodeAsync(request.PedidoId, request.Amount);

        pagamento.SetQrCode(qrCode);
        pagamento.SetPreferenceId(preferenceId);

        // Salvar pagamento
        await _pagamentoRepository.CreateAsync(pagamento, cancellationToken);

        _logger.LogInformation("Checkout processado com sucesso. PagamentoId: {PagamentoId}, PreferenceId: {PreferenceId}",
            pagamento.Id, preferenceId);

        return new ProcessCheckoutCommandResult
        {
            PagamentoId = pagamento.Id,
            PedidoId = pagamento.PedidoId,
            QrCode = pagamento.QrCode!,
            PreferenceId = pagamento.PreferenceId!,
            Status = pagamento.Status.ToString(),
            TotalAmount = pagamento.Amount,
            ProcessedAt = pagamento.CreatedAt
        };
    }
}

