using Pagamento.Domain.Entities;
using Pagamento.Domain.ValueObjects;
using FluentAssertions;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;

namespace Pagamento.Tests.Domain.Pagamentos;

public class PagamentoTests
{
    [Fact]
    public void Create_WithValidData_ShouldCreatePagamento()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 100.50m;

        // Act
        var pagamento = PagamentoEntity.Create(pedidoId, amount);

        // Assert
        pagamento.Should().NotBeNull();
        pagamento.PedidoId.Should().Be(pedidoId);
        pagamento.Amount.Should().Be(amount);
        pagamento.Status.Should().Be(PagamentoStatus.Pending);
    }

    [Fact]
    public void Create_WithEmptyPedidoId_ShouldThrowException()
    {
        // Act & Assert
        var act = () => PagamentoEntity.Create(Guid.Empty, 100.50m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("PedidoId não pode ser vazio*");
    }

    [Fact]
    public void Create_WithZeroAmount_ShouldThrowException()
    {
        // Act & Assert
        var act = () => PagamentoEntity.Create(Guid.NewGuid(), 0m);
        act.Should().Throw<ArgumentException>()
            .WithMessage("Amount deve ser maior que zero*");
    }

    [Fact]
    public void SetQrCode_WithValidQrCode_ShouldSetQrCode()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        var qrCode = "https://qr-code-example.com";

        // Act
        pagamento.SetQrCode(qrCode);

        // Assert
        pagamento.QrCode.Should().Be(qrCode);
    }

    [Fact]
    public void SetQrCode_WithEmptyQrCode_ShouldThrowException()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);

        // Act & Assert
        var act = () => pagamento.SetQrCode("");
        act.Should().Throw<ArgumentException>()
            .WithMessage("QrCode não pode ser vazio*");
    }

    [Fact]
    public void SetPreferenceId_WithValidPreferenceId_ShouldSetPreferenceId()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        var preferenceId = "pref_123456";

        // Act
        pagamento.SetPreferenceId(preferenceId);

        // Assert
        pagamento.PreferenceId.Should().Be(preferenceId);
    }

    [Fact]
    public void Confirm_WhenStatusIsPending_ShouldConfirmPagamento()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        var pagamentoId = "pay_123456";

        // Act
        pagamento.Confirm(pagamentoId);

        // Assert
        pagamento.Status.Should().Be(PagamentoStatus.Approved);
        pagamento.PagamentoId.Should().Be(pagamentoId);
        pagamento.PaidAt.Should().NotBeNull();
    }

    [Fact]
    public void Confirm_WhenStatusIsNotPending_ShouldThrowException()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        pagamento.Confirm("pay_123456");
        var newPagamentoId = "pay_789012";

        // Act & Assert
        var act = () => pagamento.Confirm(newPagamentoId);
        act.Should().Throw<InvalidOperationException>()
            .WithMessage($"Não é possível confirmar pagamento com status {PagamentoStatus.Approved}*");
    }

    [Fact]
    public void Reject_WhenStatusIsPending_ShouldRejectPagamento()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);

        // Act
        pagamento.Reject();

        // Assert
        pagamento.Status.Should().Be(PagamentoStatus.Rejected);
    }

    [Fact]
    public void Reject_WhenStatusIsNotPending_ShouldThrowException()
    {
        // Arrange
        var pagamento = PagamentoEntity.Create(Guid.NewGuid(), 100.50m);
        pagamento.Confirm("pay_123456");

        // Act & Assert
        var act = () => pagamento.Reject();
        act.Should().Throw<InvalidOperationException>()
            .WithMessage($"Não é possível rejeitar pagamento com status {PagamentoStatus.Approved}*");
    }
}

