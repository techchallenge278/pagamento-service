using Pagamento.Domain.Shared.Entities;
using Pagamento.Domain.ValueObjects;
using System;

namespace Pagamento.Domain.Entities
{
    public class Pagamento : Entity
    {
        public Guid PedidoId { get; private set; }
        public decimal Amount { get; private set; }
        public PagamentoStatus Status { get; private set; }
        public string? QrCode { get; private set; }
        public string? PreferenceId { get; private set; }
        public string? PagamentoId { get; private set; }
        public DateTime? PaidAt { get; private set; }

        private Pagamento() { }

        private Pagamento(Guid pedidoId, decimal amount)
        {
            Id = Guid.NewGuid();
            PedidoId = pedidoId;
            Amount = amount;
            Status = PagamentoStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public static Pagamento Create(Guid pedidoId, decimal amount)
        {
            if (pedidoId == Guid.Empty)
                throw new ArgumentException("PedidoId não pode ser vazio");

            if (amount <= 0)
                throw new ArgumentException("Amount deve ser maior que zero");

            return new Pagamento(pedidoId, amount);
        }

        public void SetQrCode(string qrCode)
        {
            if (string.IsNullOrWhiteSpace(qrCode))
                throw new ArgumentException("QrCode não pode ser vazio");

            QrCode = qrCode;
            SetUpdatedAt();
        }

        public void SetPreferenceId(string preferenceId)
        {
            if (string.IsNullOrWhiteSpace(preferenceId))
                throw new ArgumentException("PreferenceId não pode ser vazio");

            PreferenceId = preferenceId;
            SetUpdatedAt();
        }

        public void Confirm(string pagamentoId)
        {
            if (Status != PagamentoStatus.Pending)
                throw new InvalidOperationException(
                    $"Não é possível confirmar pagamento com status {Status}");

            if (string.IsNullOrWhiteSpace(pagamentoId))
                throw new ArgumentException("PagamentoId não pode ser vazio");

            Status = PagamentoStatus.Approved;
            PagamentoId = pagamentoId;
            PaidAt = DateTime.UtcNow;
            SetUpdatedAt();
        }

        public void Reject(string? reason = null)
        {
            if (Status != PagamentoStatus.Pending)
                throw new InvalidOperationException(
                    $"Não é possível rejeitar pagamento com status {Status}");

            Status = PagamentoStatus.Rejected;
            SetUpdatedAt();
        }
    }
}
