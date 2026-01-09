using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Pagamento.Domain.Service;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace Pagamento.Infrastructure.Service
{
    public class MercadoPagoPagamentoService : IPagamentoService
    {
    private readonly IConfiguration _configuration;
    private readonly ILogger<MercadoPagoPagamentoService> _logger;
    private readonly HttpClient _httpClient;
    private readonly string? _accessToken;

    public MercadoPagoPagamentoService(HttpClient httpClient, IConfiguration configuration, ILogger<MercadoPagoPagamentoService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;

        _accessToken = _configuration["MercadoPago:AccessToken"];

        var baseUrl = _configuration["MercadoPago:BaseUrl"]
            ?? throw new InvalidOperationException("MercadoPago:BaseUrl não configurado");
        _httpClient.BaseAddress = new Uri(baseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(30);

        if (string.IsNullOrWhiteSpace(_accessToken))
        {
            _logger.LogWarning("MercadoPago:AccessToken não configurado. O serviço de pagamento não funcionará corretamente.");
        }

        _logger.LogInformation("MercadoPago Payment Service inicializado (HTTP)");
    }

    /// <summary>
    /// Gera um QR Code para pagamento via Mercado Pago
    /// </summary>
    public async Task<(string QrCodeUrl, string PreferenceId)> GenerateQrCodeAsync(Guid orderId, decimal amount)
    {
        try
        {
            _logger.LogInformation("Gerando QR Code para pedido {OrderId} no valor de {Amount}", orderId, amount);

            if (string.IsNullOrWhiteSpace(_accessToken))
                throw new InvalidOperationException("MercadoPago:AccessToken não configurado");

            var request = new MercadoPagoCreatePreferenceRequest
            {
                Items = new List<MercadoPagoPreferenceItem>
                {
                    new()
                    {
                        Title = $"Pedido FastFood #{orderId}",
                        Description = $"Pagamento do pedido #{orderId}",
                        Quantity = 1,
                        CurrencyId = "BRL",
                        UnitPrice = amount
                    }
                },
                ExternalReference = orderId.ToString(),
                BackUrls = new MercadoPagoBackUrls
                {
                    Success = _configuration["MercadoPago:CallbackUrls:Success"],
                    Failure = _configuration["MercadoPago:CallbackUrls:Failure"],
                    Pending = _configuration["MercadoPago:CallbackUrls:Pending"]
                },
                AutoReturn = "approved",
                NotificationUrl = _configuration["MercadoPago:NotificationUrl"],
                BinaryMode = true
            };

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "checkout/preferences");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);
            httpRequest.Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(httpRequest);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Erro ao criar preferência no MercadoPago. Status: {Status}. Body: {Body}", response.StatusCode, json);
                throw new InvalidOperationException($"Erro MercadoPago: {(int)response.StatusCode}");
            }

            var preference = JsonSerializer.Deserialize<MercadoPagoCreatePreferenceResponse>(json);
            if (preference == null || string.IsNullOrWhiteSpace(preference.Id))
                throw new InvalidOperationException("Resposta inválida do MercadoPago ao criar preferência");

            var qrCodeUrl = preference.SandboxInitPoint ?? preference.InitPoint ?? string.Empty;
            return (qrCodeUrl, preference.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gerar QR Code para pedido {OrderId}", orderId);
            throw new InvalidOperationException($"Erro ao gerar QR Code: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Verifica se um pagamento foi aprovado no Mercado Pago
    /// </summary>
    public async Task<bool> VerifyPagamentoAsync(string preferenceId)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(preferenceId))
            {
                _logger.LogWarning("PreferenceId vazio ou nulo");
                return false;
            }

            _logger.LogInformation("Verificando pagamento para PreferenceId {PreferenceId}", preferenceId);

            if (string.IsNullOrWhiteSpace(_accessToken))
            {
                _logger.LogWarning("MercadoPago:AccessToken não configurado");
                return false;
            }

            using var httpRequest = new HttpRequestMessage(HttpMethod.Get, $"v1/payments/search?preference_id={Uri.EscapeDataString(preferenceId)}&limit=10&offset=0");
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _accessToken);

            using var response = await _httpClient.SendAsync(httpRequest);
            var json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Falha ao consultar pagamentos MercadoPago. Status: {Status}. Body: {Body}", response.StatusCode, json);
                return false;
            }

            var search = JsonSerializer.Deserialize<MercadoPagoPaymentsSearchResponse>(json);
            var approved = search?.Results?.Any(r => string.Equals(r.Status, "approved", StringComparison.OrdinalIgnoreCase) ||
                                                    string.Equals(r.Status, "authorized", StringComparison.OrdinalIgnoreCase)) ?? false;

            return approved;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao verificar pagamento para PreferenceId {PreferenceId}", preferenceId);
            return false;
        }
    }

    /// <summary>
    /// Processa webhook do Mercado Pago (usado pelo WebhookController)
    /// </summary>
    public bool ProcessWebhook(string paymentData, out string transactionId, out string message)
    {
        transactionId = string.Empty;
        message = string.Empty;

        try
        {
            _logger.LogInformation("Processando webhook do Mercado Pago: {PaymentData}", paymentData);

            var webhookData = JsonSerializer.Deserialize<MercadoPagoWebhookData>(paymentData);

            if (webhookData == null)
            {
                _logger.LogWarning("Dados de webhook inválidos recebidos");
                message = "Dados de pagamento inválidos";
                return false;
            }

            var isPaymentEvent = webhookData.Action?.StartsWith("payment.", StringComparison.OrdinalIgnoreCase) == true;
            var hasId = webhookData.Data?.Id != null;
            var isApproved = isPaymentEvent && hasId;

            if (isApproved)
            {
                _logger.LogInformation("Pagamento aprovado. Payment ID: {PaymentId}", webhookData.Data?.Id);
                transactionId = webhookData.Data?.Id?.ToString() ?? string.Empty;
                message = "Pagamento aprovado com sucesso";
                return true;
            }
            else
            {
                _logger.LogWarning("Pagamento não aprovado ou dados incompletos");
                transactionId = webhookData.Data?.Id?.ToString() ?? string.Empty;
                message = "Pagamento não foi aprovado";
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao processar webhook");
            message = $"Erro interno ao processar pagamento: {ex.Message}";
            return false;
        }
    }

}

// Classes para deserializar os dados do webhook do Mercado Pago
public class MercadoPagoWebhookData
{
    public string? Action { get; set; }
    public string? ApiVersion { get; set; }
    public WebhookDataInfo? Data { get; set; }
    public DateTime DateCreated { get; set; }
    public long Id { get; set; }
    public bool LiveMode { get; set; }
    public string? Type { get; set; }
    public string? UserId { get; set; }
}

public class WebhookDataInfo
{
    public long? Id { get; set; }
}

internal sealed class MercadoPagoCreatePreferenceRequest
{
    public List<MercadoPagoPreferenceItem> Items { get; set; } = new();
    public string? ExternalReference { get; set; }
    public MercadoPagoBackUrls? BackUrls { get; set; }
    public string? AutoReturn { get; set; }
    public string? NotificationUrl { get; set; }
    public bool? BinaryMode { get; set; }
}

internal sealed class MercadoPagoPreferenceItem
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int Quantity { get; set; }
    public string CurrencyId { get; set; } = "BRL";
    public decimal UnitPrice { get; set; }
}

internal sealed class MercadoPagoBackUrls
{
    public string? Success { get; set; }
    public string? Failure { get; set; }
    public string? Pending { get; set; }
}

internal sealed class MercadoPagoCreatePreferenceResponse
{
    public string? Id { get; set; }
    public string? InitPoint { get; set; }
    public string? SandboxInitPoint { get; set; }
}

internal sealed class MercadoPagoPaymentsSearchResponse
{
    public List<MercadoPagoPaymentResult>? Results { get; set; }
}

internal sealed class MercadoPagoPaymentResult
{
    public string? Status { get; set; }
    public long? Id { get; set; }
}
}

