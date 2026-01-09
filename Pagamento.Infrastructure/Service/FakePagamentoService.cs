using Microsoft.Extensions.Logging;
using Pagamento.Domain.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamento.Infrastructure.Service
{
    public class FakePagamentoService : IPagamentoService
    {

        private readonly ILogger<FakePagamentoService> _logger;

        public FakePagamentoService(ILogger<FakePagamentoService> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Gera um QR Code simulado para pagamento
        /// </summary>
        public async Task<(string QrCodeUrl, string PreferenceId)> GenerateQrCodeAsync(Guid orderId, decimal amount)
        {
            // Simula uma latência de rede
            await Task.Delay(100);

            // Gera um QR Code fake no formato do Mercado Pago para manter consistência
            var preferenceId = $"FAKE-{Guid.NewGuid()}";
            var qrCode = $"https://sandbox.mercadopago.com.br/checkout/v1/redirect?pref_id={preferenceId}";

            _logger.LogInformation("[FAKE PAYMENT] QR Code gerado para o pedido {OrderId}: {QrCode}", orderId, qrCode);
            _logger.LogInformation("[FAKE PAYMENT] Preference ID: {PreferenceId}", preferenceId);

            return (qrCode, preferenceId);
        }

        /// <summary>
        /// Verifica se um pagamento foi aprovado (simulação)
        /// </summary>
        public async Task<bool> VerifyPagamentoAsync(string preferenceId)
        {
            // Simula uma latência de rede
            await Task.Delay(50);

            if (string.IsNullOrWhiteSpace(preferenceId))
            {
                _logger.LogWarning("[FAKE PAYMENT] PreferenceId vazio ou nulo");
                return false;
            }

            // Determinístico: qualquer PreferenceId não vazio é considerado aprovado
            // (evita testes/fluidos aleatórios e simplifica o uso em DEV)
            // NOSONAR S2583: O FakePaymentService sempre retorna true propositalmente para simplificar testes/DEV
            _logger.LogInformation("[FAKE PAYMENT] Pagamento verificado com SUCESSO para PreferenceId {PreferenceId}", preferenceId);
            return true;
        }
    }
}
