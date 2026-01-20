using Pagamento.Application.Commands;
using Pagamento.Application.Common.Exceptions;
using Pagamento.Application.Services;
using Pagamento.Domain.Entities;
using Pagamento.Domain.Repositories;
using Pagamento.Domain.Service;
using Pagamento.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;

namespace Pagamento.Tests.Application.Commands;

public class ConfirmPagamentoCommandHandlerTests
{
    private readonly Mock<IPagamentoRepository> _pagamentoRepositoryMock;
    private readonly Mock<IPagamentoService> _pagamentoServiceMock;
    private readonly Mock<IPedidoServiceClient> _orderServiceClientMock;
    private readonly ConfirmPagamentoCommandHandler _handler;

    public ConfirmPagamentoCommandHandlerTests()
    {
        _pagamentoRepositoryMock = new Mock<IPagamentoRepository>();
        _pagamentoServiceMock = new Mock<IPagamentoService>();
        _orderServiceClientMock = new Mock<IPedidoServiceClient>();
        _handler = new ConfirmPagamentoCommandHandler(
            _pagamentoRepositoryMock.Object,
            _pagamentoServiceMock.Object,
            _orderServiceClientMock.Object,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<ConfirmPagamentoCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_WithValidPagamento_ShouldConfirmPagamento()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var pagamentoId = Guid.NewGuid();
        var preferenceId = "pref_123456";
        var command = new ConfirmPagamentoCommand
        {
            PedidoId = orderId,
            PagamentoId = pagamentoId.ToString()
        };

        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        pagamento.SetPreferenceId(preferenceId);

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagamento);

        _pagamentoServiceMock.Setup(x => x.VerifyPagamentoAsync(preferenceId))
            .ReturnsAsync(true);

        _pagamentoRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<PagamentoEntity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _orderServiceClientMock.Setup(x => x.UpdatePedidoStatusAsync(orderId, "Paid", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PagamentoConfirmed.Should().BeTrue();
        result.PedidoId.Should().Be(orderId);
        result.Status.Should().Be(PagamentoStatus.Approved.ToString());
        _pagamentoRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<PagamentoEntity>(), It.IsAny<CancellationToken>()), Times.Once);
        _orderServiceClientMock.Verify(x => x.UpdatePedidoStatusAsync(orderId, "Paid", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentPagamento_ShouldThrowNotFoundException()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var command = new ConfirmPagamentoCommand
        {
            PedidoId = orderId
        };

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagamentoEntity?)null);

        _pagamentoRepositoryMock.Setup(x => x.GetByPreferenceIdAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagamentoEntity?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<NotFoundException>()
            .WithMessage($"Pagamento não encontrado para o pedido {orderId}");
    }

    [Fact]
    public async Task Handle_WithAlreadyApprovedPagamento_ShouldReturnApprovedStatus()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var pagamentoId = Guid.NewGuid();
        var command = new ConfirmPagamentoCommand
        {
            PedidoId = orderId,
            PagamentoId = pagamentoId.ToString()
        };

        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        pagamento.Confirm(pagamentoId.ToString());

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagamento);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PagamentoConfirmed.Should().BeTrue();
        result.Status.Should().Be(PagamentoStatus.Approved.ToString());
        _pagamentoRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<PagamentoEntity>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithPagamentoNotApproved_ShouldReturnNotConfirmed()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var preferenceId = "pref_123456";
        var command = new ConfirmPagamentoCommand
        {
            PedidoId = orderId
        };

        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        pagamento.SetPreferenceId(preferenceId);

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagamento);

        _pagamentoServiceMock.Setup(x => x.VerifyPagamentoAsync(preferenceId))
            .ReturnsAsync(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PagamentoConfirmed.Should().BeFalse();
        result.Status.Should().Be(PagamentoStatus.Pending.ToString());
    }

    [Fact]
    public async Task Handle_WithPreferenceId_ShouldFindPagamentoByPreferenceId()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var preferenceId = "pref_123456";
        var command = new ConfirmPagamentoCommand
        {
            PedidoId = orderId,
            PreferenceId = preferenceId
        };

        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        pagamento.SetPreferenceId(preferenceId);

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagamentoEntity?)null);

        _pagamentoRepositoryMock.Setup(x => x.GetByPreferenceIdAsync(preferenceId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagamento);

        _pagamentoServiceMock.Setup(x => x.VerifyPagamentoAsync(preferenceId))
            .ReturnsAsync(true);

        _pagamentoRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<PagamentoEntity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PagamentoConfirmed.Should().BeTrue();
        _pagamentoRepositoryMock.Verify(x => x.GetByPreferenceIdAsync(preferenceId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithPedidoServiceError_ShouldStillConfirmPagamento()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var preferenceId = "pref_123456";
        var command = new ConfirmPagamentoCommand
        {
            PedidoId = orderId
        };

        var pagamento = PagamentoEntity.Create(orderId, 100.50m);
        pagamento.SetPreferenceId(preferenceId);

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(pagamento);

        _pagamentoServiceMock.Setup(x => x.VerifyPagamentoAsync(preferenceId))
            .ReturnsAsync(true);

        _pagamentoRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<PagamentoEntity>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _orderServiceClientMock.Setup(x => x.UpdatePedidoStatusAsync(orderId, "Paid", It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Service unavailable"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PagamentoConfirmed.Should().BeTrue();
        _pagamentoRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<PagamentoEntity>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
