using Pagamento.Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Pagamento.Infrastructure.Services;

public class PedidoServiceClient : IPedidoServiceClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<PedidoServiceClient> _logger;

    public PedidoServiceClient(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<PedidoServiceClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        var pedidoServiceBaseUrl =
            configuration["Services:Pedido:BaseUrl"]
            ?? throw new InvalidOperationException(
                "Services:Pedido:BaseUrl não configurado");

        _httpClient.BaseAddress = new Uri(pedidoServiceBaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(30);
    }

    public async Task<bool> UpdatePedidoStatusAsync(
        Guid orderId,
        string status,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Atualizando status do pedido {OrderId} para {Status}",
                orderId,
                status);

            var requestBody = new { Status = status };

            var response = await _httpClient.PutAsJsonAsync(
                $"/api/v1/orders/{orderId}/status",
                requestBody,
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                var error =
                    await response.Content.ReadAsStringAsync(cancellationToken);

                _logger.LogError(
                    "Erro ao atualizar pedido. StatusCode: {StatusCode}, Erro: {Erro}",
                    response.StatusCode,
                    error);

                return false;
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro inesperado ao atualizar status do pedido {OrderId}",
                orderId);

            return false;
        }
    }
}
