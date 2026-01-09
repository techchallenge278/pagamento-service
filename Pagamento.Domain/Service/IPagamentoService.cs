
namespace Pagamento.Domain.Service
{
    public interface IPagamentoService
    {

        /// <summary>
        /// Gera um QR Code para pagamento de um pedido.
        /// </summary>
        /// <param name="orderId">ID do pedido.</param>
        /// <param name="amount">Valor a ser pago.</param>
        /// <returns>Tupla contendo a URL do QR Code e o ID da preferência no Mercado Pago.</returns>
        Task<(string QrCodeUrl, string PreferenceId)> GenerateQrCodeAsync(Guid pedidoId, decimal amount);


        /// <summary>
        /// Verifica se um pagamento foi aprovado
        /// </summary>
        Task<bool> VerifyPagamentoAsync(string preferenceId);
    }
}
