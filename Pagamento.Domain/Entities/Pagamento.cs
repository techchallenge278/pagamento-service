using Pagamento.Domain.Shared.Entities;
using Pagamento.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pagamento.Domain.Entities
{
    public class Pagamento : Entity
    {
        public Guid PedidoId { get; set; }
        public decimal Amount { get; private set; }
        public PagamentoStatus Status { get; private set; }
        public string? QrCode { get; private set; }
        public string? PreferenceId { get; private set; }
        public string? PagamentoId { get; set; }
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
                throw new ArgumentException("OrderId não pode ser vazio", nameof(pedidoId));

            if (amount <= 0)
                throw new ArgumentException("Amount deve ser maior que zero", nameof(amount));

            return new Pagamento(pedidoId, amount);
        }

        public void SetQrCode(string qrCode)
        {
            if (string.IsNullOrWhiteSpace(qrCode))
                throw new ArgumentException("QrCode não pode ser vazio", nameof(qrCode));

            QrCode = qrCode;
            SetUpdatedAt();
        }

        public void SetPreferenceId(string preferenceId)
        {
            if (string.IsNullOrWhiteSpace(preferenceId))
                throw new ArgumentException("PreferenceId não pode ser vazio", nameof(preferenceId));

            PreferenceId = preferenceId;
            SetUpdatedAt();
        }

        public void Confirm(string pagamentoId)
        {
            if (Status != PagamentoStatus.Pending)
                throw new InvalidOperationException($"Não é possível confirmar pagamento com status {Status}");

            if (string.IsNullOrWhiteSpace(pagamentoId))
                throw new ArgumentException("PaymentId não pode ser vazio", nameof(pagamentoId));

            Status = PagamentoStatus.Approved;
            PagamentoId = pagamentoId;
            PaidAt = DateTime.UtcNow;
            SetUpdatedAt();
        }

        public void Reject(string? reason = null)
        {
            if (Status != PagamentoStatus.Pending)
                throw new InvalidOperationException($"Não é possível rejeitar pagamento com status {Status}");

            Status = PagamentoStatus.Rejected;
            SetUpdatedAt();
        }
    }
}
