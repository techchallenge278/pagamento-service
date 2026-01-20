using Pagamento.Application.Commands;
using Pagamento.Application.Common.Exceptions;
using Pagamento.Domain.Entities;
using Pagamento.Domain.Repositories;
using Pagamento.Domain.Service;
using FluentAssertions;
using Moq;
using PagamentoEntity = Pagamento.Domain.Entities.Pagamento;

namespace Pagamento.Tests.Application.Commands;

public class ProcessCheckoutCommandHandlerTests
{
    private readonly Mock<IPagamentoRepository> _pagamentoRepositoryMock;
    private readonly Mock<IPagamentoService> _pagamentoServiceMock;
    private readonly ProcessCheckoutCommandHandler _handler;

    public ProcessCheckoutCommandHandlerTests()
    {
        _pagamentoRepositoryMock = new Mock<IPagamentoRepository>();
        _pagamentoServiceMock = new Mock<IPagamentoService>();
        _handler = new ProcessCheckoutCommandHandler(
            _pagamentoRepositoryMock.Object,
            _pagamentoServiceMock.Object,
            Microsoft.Extensions.Logging.Abstractions.NullLogger<ProcessCheckoutCommandHandler>.Instance);
    }

    [Fact]
    public async Task Handle_WithValidData_ShouldProcessCheckout()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 100.50m;
        var command = new ProcessCheckoutCommand
        {
            PedidoId = pedidoId,
            Amount = amount
        };

        var qrCodeUrl = "https://qr-code-example.com";
        var preferenceId = "pref_123456";

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagamentoEntity?)null);

        _pagamentoServiceMock.Setup(x => x.GenerateQrCodeAsync(pedidoId, amount))
            .ReturnsAsync((qrCodeUrl, preferenceId));

        _pagamentoRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<PagamentoEntity>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagamentoEntity pagamento, CancellationToken ct) => pagamento);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.PedidoId.Should().Be(pedidoId);
        result.QrCode.Should().Be(qrCodeUrl);
        result.PreferenceId.Should().Be(preferenceId);
        _pagamentoRepositoryMock.Verify(x => x.CreateAsync(It.IsAny<PagamentoEntity>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingPagamento_ShouldThrowValidationException()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 100.50m;
        var command = new ProcessCheckoutCommand
        {
            PedidoId = pedidoId,
            Amount = amount
        };

        var existingPagamento = PagamentoEntity.Create(pedidoId, amount);

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingPagamento);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<ValidationException>()
            .WithMessage($"Já existe um pagamento para o pedido {pedidoId}");
    }

    [Fact]
    public async Task Handle_WithPagamentoServiceError_ShouldThrowException()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 100.50m;
        var command = new ProcessCheckoutCommand
        {
            PedidoId = pedidoId,
            Amount = amount
        };

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagamentoEntity?)null);

        _pagamentoServiceMock.Setup(x => x.GenerateQrCodeAsync(pedidoId, amount))
            .ThrowsAsync(new Exception("Pagamento service unavailable"));

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        await act.Should().ThrowAsync<Exception>()
            .WithMessage("Pagamento service unavailable");
    }

    [Fact]
    public async Task Handle_WithInvalidAmount_ShouldCreatePagamentoWithZeroAmount()
    {
        // Arrange
        var pedidoId = Guid.NewGuid();
        var amount = 0m;
        var command = new ProcessCheckoutCommand
        {
            PedidoId = pedidoId,
            Amount = amount
        };

        _pagamentoRepositoryMock.Setup(x => x.GetByPedidoIdAsync(pedidoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((PagamentoEntity?)null);

        // Act & Assert
        var act = async () => await _handler.Handle(command, CancellationToken.None);
        // Pagamento.Create will throw exception for invalid amount
        await act.Should().ThrowAsync<ArgumentException>();
    }
}

