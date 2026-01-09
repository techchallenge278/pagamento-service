using Pagamento.Api.Models;
using Pagamento.Application.Commands;
using Pagamento.Application.Common.Exceptions;
using Pagamento.Application.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;


namespace FastFood.Payment.Api.Controllers;

/// <summary>
/// Controlador para gerenciamento de pagamentos
/// 
/// **Finalidade:** Processa pagamentos de pedidos, gerando QR Codes e confirmando pagamentos.
/// 
/// **Fluxo de pagamento:**
/// 1. **ProcessCheckout** - Gera QR Code para pagamento do pedido
/// 2. **ConfirmPayment** - Confirma o pagamento após o cliente pagar
/// 
/// **Níveis de acesso:**
/// - **Protegidos**: ProcessCheckout, ConfirmPayment (requer autenticação)
/// </summary>
[ApiController]
[Route("api/v1/pagamento")]
[Authorize] // Todas as operações requerem autenticação
public class PagamentoController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PagamentoController> _logger;

    public PagamentoController(IMediator mediator, ILogger<PagamentoController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Processa o checkout de um pedido, gerando QR Code para pagamento
    /// </summary>
    /// <param name="PedidoId">ID do pedido a ser processado</param>
    /// <param name="amount">Valor total do pedido</param>
    /// <returns>QR Code e informações do pagamento</returns>
    ///Desabilitado para ambiente acadêmico/testes de integração entre microsserviços

    [AllowAnonymous]
    [HttpPost("checkout/{pedidoId:guid}")]
    [ProducesResponseType(typeof(ProcessCheckoutCommandResult), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ProcessCheckout(
        [FromRoute] Guid pedidoId,
        [FromQuery] decimal amount)
    {
        _logger.LogInformation("Processando checkout para pedido {PedidoId} com valor {Amount}", pedidoId, amount);

        try
        {
            if (amount <= 0)
            {
                return BadRequest(new ErrorResponse { Errors = new List<string> { "O valor do pedido deve ser maior que zero" } });
            }

            var command = new ProcessCheckoutCommand
            {
                PedidoId = pedidoId,
                Amount = amount
            };

            var result = await _mediator.Send(command);

            _logger.LogInformation("Checkout processado com sucesso. PagamentoId: {PagamentoId}, PedidoId: {PedidoId}",
                result.PagamentoId, result.PedidoId);

            return CreatedAtAction(
                nameof(GetPaymentStatus),
                new { pedidoId = result.PedidoId },
                result);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Pedido não encontrado: {PedidoId}", pedidoId);
            return NotFound(new ErrorResponse { Errors = new List<string> { ex.Message } });
        }
        catch (Pagamento.Application.Common.Exceptions.ValidationException ex)
        {
            _logger.LogWarning(ex, "Erro de validação no checkout: {Message}", ex.Message);
            return BadRequest(new ErrorResponse { Errors = new List<string> { ex.Message } });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar checkout para pedido {PedidoId}", pedidoId);
            return StatusCode(500, new ErrorResponse { Errors = new List<string> { "Erro ao processar checkout" } });
        }
    }

    /// <summary>
    /// Confirma o pagamento de um pedido
    /// </summary>
    /// <param name="pedidoId">ID do pedido a ser confirmado</param>
    /// <param name="preferenceId">ID da preferência no Mercado Pago (opcional)</param>
    /// <param name="paymentId">ID do pagamento no gateway (opcional)</param>
    /// <returns>Status da confirmação do pagamento</returns>
    /// Desabilitado para ambiente acadêmico/testes de integração entre microsserviços
    [AllowAnonymous]
    [HttpPost("confirm/{pedidoId:guid}")]
    [ProducesResponseType(typeof(ConfirmPagamentoCommandResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConfirmPayment(
        [FromRoute] Guid pedidoId,
        [FromQuery] string? preferenceId = null,
        [FromQuery] string? pagamentoId = null)
    {
        _logger.LogInformation("Confirmando pagamento para pedido {PedidoId}", pedidoId);

        try
        {
            var command = new ConfirmPagamentoCommand
            {
                PedidoId = pedidoId,
                PreferenceId = preferenceId,
                PagamentoId = pagamentoId
            };

            var result = await _mediator.Send(command);

            if (result.PagamentoConfirmed)
            {
                _logger.LogInformation("Pagamento confirmado com sucesso. PagamentoId: {PagamentoId}, PedidoId: {PedidoId}",
                    result.PagamentoId, result.PedidoId);
            }
            else
            {
                _logger.LogWarning("Pagamento não foi confirmado. PagamentoId: {PagamentoId}, PedidoId: {PedidoId}",
                    result.PagamentoId, result.PedidoId);
            }

            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Pagamento não encontrado para pedido: {PedidoId}", pedidoId);
            return NotFound(new ErrorResponse { Errors = new List<string> { ex.Message } });
        }
        catch (Pagamento.Application.Common.Exceptions.ValidationException ex)
        {
            _logger.LogWarning(ex, "Erro de validação na confirmação: {Message}", ex.Message);
            return BadRequest(new ErrorResponse { Errors = new List<string> { ex.Message } });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao confirmar pagamento para pedido {PedidoId}", pedidoId);
            return StatusCode(500, new ErrorResponse { Errors = new List<string> { "Erro ao confirmar pagamento" } });
        }
    }

    /// <summary>
    /// Obtém o status do pagamento de um pedido
    /// </summary>
    /// <param name="pedidoId">ID do pedido</param>
    /// <returns>Status do pagamento</returns>
    [AllowAnonymous]
    [HttpGet("status/{pedidoId:guid}")]
    [ProducesResponseType(typeof(GetPagamentoStatusQueryResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPaymentStatus([FromRoute] Guid pedidoId)
    {
        _logger.LogInformation("Buscando status do pagamento para pedido {PedidoId}", pedidoId);

        try
        {
            var query = new GetPagamentoStatusQuery { PedidoId = pedidoId };
            var result = await _mediator.Send(query);

            if (!result.Success)
            {
                _logger.LogWarning("Pagamento não encontrado para pedido {PedidoId}", pedidoId);
                return NotFound(new ErrorResponse { Errors = new List<string> { result.Error ?? "Pagamento não encontrado" } });
            }

            _logger.LogInformation("Status do pagamento encontrado. PaymentId: {PagamentoId}, Status: {Status}",
                result.PagamentoId, result.Status);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar status do pagamento para pedido {PedidoId}", pedidoId);
            return StatusCode(500, new ErrorResponse { Errors = new List<string> { "Erro ao buscar status do pagamento" } });
        }
    }
}

