using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Pagamento.Infrastructure.Service;
using System.Text;

namespace Pagamento.Api.Controllers
{
    /// <summary>
    /// Controlador para receber webhooks do Mercado Pago
    /// 
    /// **Finalidade:** Recebe notificações do Mercado Pago sobre mudanças no status de pagamentos.
    /// 
    /// **Importante:**
    /// - Este endpoint é público (AllowAnonymous) pois é chamado pelo Mercado Pago
    /// - Sempre retorna 200 OK para evitar reenvios desnecessários
    /// - Processa webhooks de forma assíncrona
    /// </summary>
    [ApiController]
    [Route("api/v1/webhooks")]
    [AllowAnonymous] // Permite acesso sem autenticação, pois é chamado pelo Mercado Pago
    public class WebhookController : ControllerBase
    {
        private readonly ILogger<WebhookController> _logger;
        private readonly MercadoPagoPagamentoService? _mercadoPagoService;

        public WebhookController(
            ILogger<WebhookController> logger,
            IServiceProvider serviceProvider)
        {
            _logger = logger;

            // Verificar se o serviço MercadoPago está configurado
            try
            {
                _mercadoPagoService = serviceProvider.GetService<MercadoPagoPagamentoService>();
                if (_mercadoPagoService == null)
                {
                    _logger.LogWarning("MercadoPago service não configurado - webhooks serão ignorados");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "MercadoPago service não disponível: {Message}", ex.Message);
                _mercadoPagoService = null;
            }
        }

        /// <summary>
        /// Recebe webhook do Mercado Pago sobre mudanças no status de pagamentos
        /// </summary>
        /// <returns>Status 200 OK para confirmar recebimento ao Mercado Pago</returns>
        /// <response code="200">Webhook recebido e processado (sempre retorna 200)</response>
        [HttpPost("mercadopago")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> MercadoPagoWebhook()
        {
            try
            {
                if (_mercadoPagoService == null)
                {
                    _logger.LogWarning("Webhook recebido mas MercadoPago service não está configurado");
                    return Ok(); // Retorna OK para evitar reenvio
                }

                using var reader = new StreamReader(Request.Body, Encoding.UTF8);
                var requestBody = await reader.ReadToEndAsync();

                _logger.LogInformation("Webhook recebido do Mercado Pago: {RequestBody}", requestBody);

                if (string.IsNullOrEmpty(requestBody))
                {
                    _logger.LogWarning("Webhook recebido com corpo vazio");
                    return Ok(); // Retorna OK para evitar reenvio
                }

                // Processar o webhook através do serviço MercadoPago
                var isSuccess = _mercadoPagoService.ProcessWebhook(requestBody, out var transactionId, out var message);

                if (isSuccess && !string.IsNullOrEmpty(transactionId))
                {
                    _logger.LogInformation("Webhook processado com sucesso. Transaction ID: {TransactionId}", transactionId);

                    // Tentar confirmar o pagamento automaticamente
                    // Extrair OrderId do webhook (pode estar no ExternalReference ou similar)
                    // Por enquanto, apenas logamos - a confirmação pode ser feita manualmente ou via outro mecanismo
                    _logger.LogInformation("Webhook indica pagamento aprovado. TransactionId: {TransactionId}", transactionId);
                }
                else
                {
                    _logger.LogWarning("Falha ao processar webhook: {Message}", message);
                }

                // Sempre retorna 200 OK para o Mercado Pago confirmar que recebemos o webhook
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar webhook do Mercado Pago");

                // Mesmo com erro, retorna 200 OK para evitar reenvio desnecessário
                return Ok();
            }
        }

        /// <summary>
        /// Endpoint de teste para verificar se o webhook está funcionando
        /// </summary>
        /// <returns>Mensagem confirmando que o webhook está funcionando</returns>
        /// <response code="200">Endpoint funcionando corretamente</response>
        [HttpGet("test")]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        public IActionResult Test()
        {
            return Ok(new
            {
                Message = "Webhook endpoint is working",
                Timestamp = DateTime.UtcNow,
                MercadoPagoConfigured = _mercadoPagoService != null
            });
        }
    }
}
